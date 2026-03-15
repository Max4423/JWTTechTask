using System.Text.Json.Serialization;

namespace JwtTechTask.Models
{
    public class UserTransactions
    {
        [JsonPropertyName("userId")]
        public string UserId { get; set; } = string.Empty;

        [JsonPropertyName("transactions")]
        public List<Transaction> Transactions { get; set; } = new();
    }
}