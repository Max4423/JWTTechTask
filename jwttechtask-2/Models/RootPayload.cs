using System.Text.Json.Serialization;

namespace JwtTechTask.Models
{
    public class RootPayload
    {
        [JsonPropertyName("data")]
        public List<UserTransactions> Data { get; set; } = new();
    }
}