using System.Text;
using System.Text.Json;
using JwtTechTask.Models;

namespace JwtTechTask.Services
{
    public class JwtDecoder : IJwtDecoder
    {
        public RootPayload Decode(string jwt)
        {
            if (string.IsNullOrWhiteSpace(jwt))
            {
                throw new ArgumentException("JWT cannot be null or empty.", nameof(jwt));
            }

            var parts = jwt.Split('.');
            if (parts.Length != 3)
            {
                throw new ArgumentException("JWT must contain three parts.", nameof(jwt));
            }

            string payloadPart = parts[1];
            string json = DecodeBase64UrlToString(payloadPart);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var payload = JsonSerializer.Deserialize<RootPayload>(json, options);
            if (payload == null)
            {
                throw new InvalidOperationException("Unable to deserialize the payload.");
            }

            return payload;
        }

        private static string DecodeBase64UrlToString(string base64Url)
        {
            string padded = base64Url.Replace('-', '+').Replace('_', '/');
            switch (padded.Length % 4)
            {
                case 2:
                    padded += "==";
                    break;
                case 3:
                    padded += "=";
                    break;
            }

            var bytes = Convert.FromBase64String(padded);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}