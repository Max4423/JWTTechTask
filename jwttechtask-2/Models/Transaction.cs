using System.Text.Json.Serialization;

namespace JwtTechTask.Models
{
    public class Transaction
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;

        [JsonPropertyName("meta")]
        public TransactionMeta Meta { get; set; } = new();

        [JsonPropertyName("status")]
        public TransactionStatus Status { get; set; } = null!;
    }
}