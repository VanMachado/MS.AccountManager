using MS.AccountManager.Domain.Enums;
using System.Text.Json.Serialization;

namespace MS.AccountManager.Domain.Entities
{
    public class Client
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("nomeTitular")]
        public string ClientName { get; set; } = string.Empty;
        [JsonPropertyName("cpf")]
        public string Document { get; set; } = string.Empty;
        [JsonPropertyName("status")]
        public AccountStatus Status { get; set; }
    }
}
