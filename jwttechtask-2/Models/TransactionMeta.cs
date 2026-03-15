using System.Text.Json.Serialization;

namespace JwtTechTask.Models
{
    public class TransactionMeta
    {
        [JsonPropertyName("source")]
        public string Source { get; set; } = string.Empty;

        [JsonPropertyName("confirmed")]
        public bool Confirmed { get; set; }
    }
}