using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using SLNE.Core.Models;

namespace SLNE.Core.Network
{
    public class ClientAgent : UdpCommunicator
    {
        public IPEndPoint ServerEndpoint { get; set; }

        public ClientAgent(int port = 0) : base(port)
        {
        }

        public async Task DiscoverServerAsync(int serverPort = 11000)
        {
            var discoveryData = new SLAData
            {
                Type = MessageType.Discovery,
                Timestamp = DateTime.Now
            };

            _udpClient.EnableBroadcast = true;
            await SendBroadcastAsync(discoveryData, serverPort);
        }

        public async Task SendMatrixAsync(Matrix A, double[] b, IPEndPoint serverEndpoint)
        {
            var data = new SLAData
            {
                Type = MessageType.MatrixData,
                MatrixSize = A.Rows,
                MatrixA = A.Serialize(),
                VectorB = SerializeVector(b),
                VectorSize = b.Length,
                Timestamp = DateTime.Now
            };

            await SendAsync(data, serverEndpoint);
        }

        private string SerializeVector(double[] vector)
        {
            if (vector == null || vector.Length == 0)
                return "";

            var sb = new StringBuilder();
            for (int i = 0; i < vector.Length; i++)
            {
                sb.Append(vector[i].ToString(System.Globalization.CultureInfo.InvariantCulture));
                if (i < vector.Length - 1)
                    sb.Append(";");
            }
            return sb.ToString();
        }
    }
}