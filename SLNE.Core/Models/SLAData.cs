using System;
using System.Text;
using System.Text.Json;

namespace SLNE.Core.Models
{
    public enum MessageType
    {
        Discovery = 1,
        DiscoveryResponse,
        MatrixData,
        Solution,
        Error
    }

    public enum ExecutionMode
    {
        Sequential = 0,
        Parallel = 1,
        Both = 2
    }

    [Serializable]
    public class SLAData
    {
        public MessageType Type { get; set; }
        public int MatrixSize { get; set; }
        public string? MatrixA { get; set; }
        public string? VectorB { get; set; }
        public int VectorSize { get; set; }
        public string? SolutionX { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime Timestamp { get; set; }

        public ExecutionMode Mode { get; set; } = ExecutionMode.Both;

        public double TimeSequentialMs { get; set; }
        public double TimeParallelMs { get; set; }

        public string? SequentialSolution { get; set; }
        public string? ParallelSolution { get; set; }

        public SLAData()
        {
            Timestamp = DateTime.Now;
        }

        public byte[] ToBytes()
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };
            var json = JsonSerializer.Serialize(this, options);
            return Encoding.UTF8.GetBytes(json);
        }

        public static SLAData FromBytes(byte[] data)
        {
            var json = Encoding.UTF8.GetString(data);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };
            return JsonSerializer.Deserialize<SLAData>(json, options) ?? new SLAData();
        }
    }
}