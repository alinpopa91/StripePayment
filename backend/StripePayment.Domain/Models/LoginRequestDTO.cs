using System.Text.Json.Serialization;

namespace StripePaymentAPI.Models
{
    public class LoginRequestDTO
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }
}
