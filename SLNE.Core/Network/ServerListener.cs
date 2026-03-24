using System.Net;
using SLNE.Core.Models;

namespace SLNE.Core.Network
{
    public class ServerListener : UdpCommunicator
    {
        public ServerListener(int port = 11000) : base(port)
        {
        }

        public async void SendResponse(SLAData data, IPEndPoint clientEndpoint)
        {
            await SendAsync(data, clientEndpoint);
        }
    }
}