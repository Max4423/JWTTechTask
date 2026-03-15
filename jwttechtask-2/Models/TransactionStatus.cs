using System.Text.Json;
using System.Text.Json.Serialization;

namespace JwtTechTask.Models
{
    [JsonConverter(typeof(TransactionStatusJsonConverter))]
    public class TransactionStatus
    {
        public string? AsString { get; }
        public int? AsInt { get; }

        public TransactionStatus(string value)
        {
            AsString = value;
        }

        public TransactionStatus(int value)
        {
            AsInt = value;
        }

        public override string ToString()
        {
            return AsString ?? AsInt?.ToString() ?? string.Empty;
        }
    }

    public class TransactionStatusJsonConverter : JsonConverter<TransactionStatus>
    {
        public override TransactionStatus Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.String => new TransactionStatus(reader.GetString() ?? string.Empty),
                JsonTokenType.Number when reader.TryGetInt32(out var intValue) => new TransactionStatus(intValue),
                _ => throw new JsonException("Unsupported status type.")
            };
        }

        public override void Write(Utf8JsonWriter writer, TransactionStatus value, JsonSerializerOptions options)
        {
            if (value.AsString != null)
            {
                writer.WriteStringValue(value.AsString);
            }
            else if (value.AsInt.HasValue)
            {
                writer.WriteNumberValue(value.AsInt.Value);
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }
}