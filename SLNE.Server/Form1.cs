using System;
using System.Diagnostics;
using System.Net;
using System.Threading.Tasks;
using System.Windows.Forms;
using SLNE.Core.Models;
using SLNE.Core.Network;
using SLNE.Core.Solvers;
using Matrix = SLNE.Core.Models.Matrix;

namespace SLNE.Server
{
    public partial class Form1 : Form
    {
        private ServerListener? _server;
        private LUSolver _luSolver;
        private ParallelLUSolver _parallelLUSolver;

        public Form1()
        {
            InitializeComponent();
            _luSolver = new LUSolver();
            _parallelLUSolver = new ParallelLUSolver();

            if (comboBoxMode != null)
                comboBoxMode.SelectedIndex = 2; // Both
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                int port = (int)numericPort.Value;
                _server = new ServerListener(port);
                _server.OnMessageReceived += OnMessageReceived;
                _server.OnError += OnError;
                _server.Start();

                LogMessage($"Сервер запущен на порту {port}");

                // Получаем текст режима безопасно
                string modeText = GetComboBoxText();
                LogMessage($"Режим: {modeText}");

                UpdateStatus("Работает");
                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска: {ex.Message}");
            }
        }

        // Безопасное получение текста из комбобокса
        private string GetComboBoxText()
        {
            if (InvokeRequired)
            {
                return (string)Invoke(new Func<string>(GetComboBoxText));
            }
            return comboBoxMode?.Text ?? "Оба метода";
        }

        // Безопасное получение выбранного индекса
        private int GetSelectedIndex()
        {
            if (InvokeRequired)
            {
                return (int)Invoke(new Func<int>(GetSelectedIndex));
            }
            return comboBoxMode?.SelectedIndex ?? 2;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _server?.Stop();
            LogMessage("Сервер остановлен");
            UpdateStatus("Остановлен");
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private async void OnMessageReceived(SLAData data, IPEndPoint remoteEndPoint)
        {
            try
            {
                LogMessage($"Получено сообщение от {remoteEndPoint.Address}:{remoteEndPoint.Port}, тип: {data.Type}");

                switch (data.Type)
                {
                    case MessageType.Discovery:
                        await HandleDiscovery(data, remoteEndPoint);
                        break;

                    case MessageType.MatrixData:
                        // Получаем режим безопасно
                        ExecutionMode mode = data.Mode;
                        int selectedIndex = GetSelectedIndex();

                        if (selectedIndex != 2) // Если не "Оба метода"
                        {
                            mode = (ExecutionMode)selectedIndex;
                        }
                        await HandleMatrix(data, remoteEndPoint, mode);
                        break;

                    default:
                        LogMessage($"Неизвестный тип сообщения: {data.Type}");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка обработки: {ex.Message}");
            }
        }

        private async Task HandleDiscovery(SLAData data, IPEndPoint remoteEndPoint)
        {
            var response = new SLAData
            {
                Type = MessageType.DiscoveryResponse,
                Timestamp = DateTime.Now
            };

            if (_server != null)
                await _server.SendAsync(response, remoteEndPoint);
            LogMessage($"Отправлен ответ на Discovery клиенту {remoteEndPoint.Address}");
        }

        private async Task HandleMatrix(SLAData data, IPEndPoint remoteEndPoint, ExecutionMode mode)
        {
            try
            {
                LogMessage($"Начало решения СЛАУ размерности {data.MatrixSize}...");
                LogMessage($"Режим выполнения: {mode}");

                if (string.IsNullOrEmpty(data.MatrixA) || string.IsNullOrEmpty(data.VectorB))
                {
                    throw new Exception("Получены пустые данные");
                }

                var matrixA = Matrix.Deserialize(data.MatrixA);
                var vectorB = DeserializeVector(data.VectorB, data.VectorSize);

                LogMessage($"Матрица: {matrixA.Rows}x{matrixA.Columns}, Вектор: {vectorB.Length} элементов");

                if (matrixA.Rows != vectorB.Length)
                {
                    throw new Exception($"Размерность матрицы ({matrixA.Rows}) не соответствует размеру вектора ({vectorB.Length})");
                }

                // Прогрев JIT
                WarmupSolvers();

                var response = new SLAData
                {
                    Type = MessageType.Solution,
                    MatrixSize = data.MatrixSize,
                    Mode = mode,
                    Timestamp = DateTime.Now
                };

                switch (mode)
                {
                    case ExecutionMode.Sequential:
                        var sw1 = Stopwatch.StartNew();
                        var solution1 = _luSolver.Solve(matrixA, vectorB);
                        sw1.Stop();

                        response.SolutionX = SerializeVector(solution1);
                        response.TimeSequentialMs = sw1.Elapsed.TotalMilliseconds;

                        LogMessage($"Однопоточный LU: {response.TimeSequentialMs:F2} мс");
                        break;

                    case ExecutionMode.Parallel:
                        var sw2 = Stopwatch.StartNew();
                        var solution2 = _parallelLUSolver.Solve(matrixA, vectorB);
                        sw2.Stop();

                        response.SolutionX = SerializeVector(solution2);
                        response.TimeParallelMs = sw2.Elapsed.TotalMilliseconds;

                        LogMessage($"Многопоточный LU: {response.TimeParallelMs:F2} мс");
                        break;

                    case ExecutionMode.Both:
                        var swSeq = Stopwatch.StartNew();
                        var solSeq = _luSolver.Solve(matrixA, vectorB);
                        swSeq.Stop();

                        var swPar = Stopwatch.StartNew();
                        var solPar = _parallelLUSolver.Solve(matrixA, vectorB);
                        swPar.Stop();

                        response.SequentialSolution = SerializeVector(solSeq);
                        response.ParallelSolution = SerializeVector(solPar);
                        response.TimeSequentialMs = swSeq.Elapsed.TotalMilliseconds;
                        response.TimeParallelMs = swPar.Elapsed.TotalMilliseconds;

                        response.SolutionX = SerializeVector(solPar);

                        double maxDiff = 0;
                        for (int i = 0; i < solSeq.Length; i++)
                        {
                            double diff = Math.Abs(solSeq[i] - solPar[i]);
                            if (diff > maxDiff) maxDiff = diff;
                        }

                        LogMessage($"Однопоточный LU: {response.TimeSequentialMs:F2} мс");
                        LogMessage($"Многопоточный LU: {response.TimeParallelMs:F2} мс");
                        LogMessage($"Разница между методами: {maxDiff:F10}");

                        if (response.TimeParallelMs > 0)
                        {
                            double speedup = response.TimeSequentialMs / response.TimeParallelMs;
                            LogMessage($"Ускорение: {speedup:F2}x");
                        }
                        break;
                }

                if (_server != null)
                    await _server.SendAsync(response, remoteEndPoint);
                LogMessage($"Решение отправлено клиенту {remoteEndPoint.Address}");
            }
            catch (Exception ex)
            {
                LogMessage($"Ошибка решения: {ex.Message}");

                var errorResponse = new SLAData
                {
                    Type = MessageType.Error,
                    ErrorMessage = ex.Message,
                    Timestamp = DateTime.Now
                };

                if (_server != null)
                    await _server.SendAsync(errorResponse, remoteEndPoint);
            }
        }

        private void WarmupSolvers()
        {
            try
            {
                var warmupMatrix = new Matrix(2, 2);
                var warmupVector = new double[2];
                warmupMatrix[0, 0] = 1; warmupMatrix[0, 1] = 1;
                warmupMatrix[1, 0] = 1; warmupMatrix[1, 1] = 2;
                warmupVector[0] = 2; warmupVector[1] = 3;

                _luSolver.Solve(warmupMatrix, warmupVector);
                _parallelLUSolver.Solve(warmupMatrix, warmupVector);
            }
            catch { }
        }

        private void OnError(Exception ex)
        {
            LogMessage($"Ошибка сети: {ex.Message}");
        }

        private void LogMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(LogMessage), message);
                return;
            }

            if (richTextBox1 != null)
            {
                richTextBox1.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\r\n");
                richTextBox1.ScrollToCaret();
            }
        }

        private void UpdateStatus(string status)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(UpdateStatus), status);
                return;
            }

            if (lblStatus != null)
                lblStatus.Text = $"Статус: {status}";
        }

        private string SerializeVector(double[] vector)
        {
            if (vector == null || vector.Length == 0)
                return "";

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < vector.Length; i++)
            {
                sb.Append(vector[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
                if (i < vector.Length - 1)
                    sb.Append(";");
            }
            return sb.ToString();
        }

        private double[] DeserializeVector(string data, int expectedSize)
        {
            if (string.IsNullOrEmpty(data))
                return new double[0];

            var parts = data.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            var result = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (double.TryParse(parts[i], System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    result[i] = value;
                }
                else
                {
                    result[i] = 0;
                }
            }
            return result;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _server?.Stop();
            base.OnFormClosing(e);
        }

        private void comboBoxMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Этот метод вызывается только из UI потока, здесь Invoke не нужен
            if (_server != null && _server.IsRunning)
            {
                if (comboBoxMode != null)
                    LogMessage($"Режим изменен на: {comboBoxMode.Text}");
            }
        }
    }
}