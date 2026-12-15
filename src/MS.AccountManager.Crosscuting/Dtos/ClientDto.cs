using System.Text.Json.Serialization;

namespace MS.AccountManager.Crosscuting.Dtos
{
    public class ClientDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("nomeTitular")]
        public string ClientName { get; set; } = string.Empty;

        [JsonPropertyName("cpf")]
        public string Document { get; set; } = string.Empty;

        [JsonPropertyName("status")]
        public int Status { get; set; }
    }
}
