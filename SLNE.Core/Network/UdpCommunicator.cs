using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using SLNE.Core.Models;

namespace SLNE.Core.Network
{
    public abstract class UdpCommunicator : IDisposable
    {
        protected UdpClient _udpClient;
        protected int _port;
        protected CancellationTokenSource _cts;
        private bool _isRunning; // Изменено на private, добавим свойство для доступа
        protected const int MAX_PACKET_SIZE = 60000;
        protected const int HEADER_SIZE = 12;

        private Dictionary<string, Dictionary<int, byte[]>> _fragmentBuffers = new Dictionary<string, Dictionary<int, byte[]>>();
        private Dictionary<string, int> _expectedFragments = new Dictionary<string, int>();
        private Dictionary<string, DateTime> _fragmentTimestamps = new Dictionary<string, DateTime>();
        private Timer _cleanupTimer;

        public event Action<SLAData, IPEndPoint> OnMessageReceived;
        public event Action<Exception> OnError;
        public event Action<string> OnInfo;

        // Свойство для доступа к состоянию
        public bool IsRunning => _isRunning;

        protected UdpCommunicator(int port = 0)
        {
            _port = port;
            _cts = new CancellationTokenSource();
            _cleanupTimer = new Timer(CleanupStaleFragments, null, 10000, 10000);
        }

        public virtual void Start()
        {
            if (_isRunning) return;

            try
            {
                _udpClient = new UdpClient(_port);
                _udpClient.EnableBroadcast = true;
                _udpClient.Client.ReceiveBufferSize = MAX_PACKET_SIZE * 100;
                _udpClient.Client.SendBufferSize = MAX_PACKET_SIZE * 100;
                _isRunning = true;
                Task.Run(ListenLoop, _cts.Token);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex);
                throw;
            }
        }

        public virtual void Stop()
        {
            _isRunning = false;
            _cts?.Cancel();
            _cleanupTimer?.Dispose();
            _udpClient?.Close();
            _udpClient?.Dispose();
        }

        public async Task SendWithFragmentationAsync(byte[] data, IPEndPoint endpoint)
        {
            if (data.Length <= MAX_PACKET_SIZE)
            {
                await _udpClient.SendAsync(data, data.Length, endpoint);
                return;
            }

            string messageId = Guid.NewGuid().ToString("N").Substring(0, 8);
            int totalFragments = (int)Math.Ceiling((double)data.Length / (MAX_PACKET_SIZE - HEADER_SIZE));

            for (int i = 0; i < totalFragments; i++)
            {
                int offset = i * (MAX_PACKET_SIZE - HEADER_SIZE);
                int size = Math.Min(MAX_PACKET_SIZE - HEADER_SIZE, data.Length - offset);

                byte[] fragment = new byte[size + HEADER_SIZE];

                byte[] idBytes = System.Text.Encoding.ASCII.GetBytes(messageId);
                Array.Copy(idBytes, 0, fragment, 0, 8);

                fragment[8] = (byte)(totalFragments >> 8);
                fragment[9] = (byte)(totalFragments & 0xFF);
                fragment[10] = (byte)(i >> 8);
                fragment[11] = (byte)(i & 0xFF);

                Array.Copy(data, offset, fragment, HEADER_SIZE, size);

                await _udpClient.SendAsync(fragment, fragment.Length, endpoint);

                if (i % 10 == 9) await Task.Delay(1);
            }
        }

        public async Task SendAsync(SLAData data, IPEndPoint endpoint)
        {
            try
            {
                var bytes = data.ToBytes();
                await SendWithFragmentationAsync(bytes, endpoint);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex);
                throw;
            }
        }

        public async Task SendBroadcastAsync(SLAData data, int port)
        {
            try
            {
                _udpClient.EnableBroadcast = true;
                var broadcastEndpoint = new IPEndPoint(IPAddress.Broadcast, port);
                await SendAsync(data, broadcastEndpoint);
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex);
                throw;
            }
        }

        private async Task ListenLoop()
        {
            while (_isRunning && !_cts.Token.IsCancellationRequested)
            {
                try
                {
                    var result = await _udpClient.ReceiveAsync();

                    if (result.Buffer.Length >= HEADER_SIZE)
                    {
                        try
                        {
                            byte[] idBytes = new byte[8];
                            Array.Copy(result.Buffer, 0, idBytes, 0, 8);
                            string messageId = System.Text.Encoding.ASCII.GetString(idBytes).TrimEnd('\0');

                            int totalFragments = (result.Buffer[8] << 8) | result.Buffer[9];
                            int fragmentIndex = (result.Buffer[10] << 8) | result.Buffer[11];

                            if (totalFragments > 0 && totalFragments < 10000 &&
                                fragmentIndex >= 0 && fragmentIndex < totalFragments &&
                                !string.IsNullOrEmpty(messageId) && messageId.Length == 8)
                            {
                                await ProcessFragment(messageId, totalFragments, fragmentIndex,
                                    result.Buffer, result.RemoteEndPoint);
                                continue;
                            }
                        }
                        catch
                        {
                            // Не фрагмент
                        }
                    }

                    try
                    {
                        var data = SLAData.FromBytes(result.Buffer);
                        OnMessageReceived?.Invoke(data, result.RemoteEndPoint);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[UDP] Не удалось распарсить сообщение: {ex.Message}");
                    }
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    OnError?.Invoke(ex);
                }
            }
        }

        private async Task ProcessFragment(string messageId, int totalFragments, int fragmentIndex,
            byte[] fragmentData, IPEndPoint remoteEndPoint)
        {
            string key = $"{remoteEndPoint.Address}:{remoteEndPoint.Port}_{messageId}";

            lock (_fragmentBuffers)
            {
                if (!_fragmentBuffers.ContainsKey(key))
                {
                    _fragmentBuffers[key] = new Dictionary<int, byte[]>();
                    _expectedFragments[key] = totalFragments;
                    _fragmentTimestamps[key] = DateTime.Now;
                }

                if (_fragmentBuffers[key].ContainsKey(fragmentIndex))
                {
                    return;
                }

                byte[] data = new byte[fragmentData.Length - HEADER_SIZE];
                Array.Copy(fragmentData, HEADER_SIZE, data, 0, data.Length);

                _fragmentBuffers[key][fragmentIndex] = data;

                if (_fragmentBuffers[key].Count == totalFragments)
                {
                    List<byte> completeMessage = new List<byte>();
                    for (int i = 0; i < totalFragments; i++)
                    {
                        if (!_fragmentBuffers[key].ContainsKey(i))
                        {
                            _fragmentBuffers.Remove(key);
                            _expectedFragments.Remove(key);
                            _fragmentTimestamps.Remove(key);
                            return;
                        }
                        completeMessage.AddRange(_fragmentBuffers[key][i]);
                    }

                    _fragmentBuffers.Remove(key);
                    _expectedFragments.Remove(key);
                    _fragmentTimestamps.Remove(key);

                    try
                    {
                        var dataObj = SLAData.FromBytes(completeMessage.ToArray());
                        OnMessageReceived?.Invoke(dataObj, remoteEndPoint);
                    }
                    catch (Exception ex)
                    {
                        OnError?.Invoke(new Exception($"Ошибка десериализации: {ex.Message}"));
                    }
                }
            }

            await Task.CompletedTask;
        }

        private void CleanupStaleFragments(object state)
        {
            try
            {
                var now = DateTime.Now;
                var keysToRemove = new List<string>();

                lock (_fragmentBuffers)
                {
                    foreach (var kvp in _fragmentTimestamps)
                    {
                        if ((now - kvp.Value).TotalSeconds > 30)
                        {
                            keysToRemove.Add(kvp.Key);
                        }
                    }

                    foreach (var key in keysToRemove)
                    {
                        _fragmentBuffers.Remove(key);
                        _expectedFragments.Remove(key);
                        _fragmentTimestamps.Remove(key);
                    }
                }
            }
            catch (Exception ex)
            {
                OnError?.Invoke(new Exception($"Ошибка очистки: {ex.Message}"));
            }
        }

        public void Dispose()
        {
            Stop();
            _cts?.Dispose();
        }
    }
}