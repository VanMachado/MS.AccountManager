using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Domain.Enums;
using System.Text.Json.Serialization;

namespace MS.AccountManager.Domain.Entities
{
    public class Client
    {
        [JsonIgnore]        
        public int Id { get; set; }
        [JsonPropertyName("nomeTitular")]
        public string ClientName { get; set; } = string.Empty;
        [JsonPropertyName("cpf")]
        public string Document { get; set; } = string.Empty;
        [JsonPropertyName("status")]
        public AccountStatus Status { get; set; }

        public static ClientDto Build(Client client, int id)
        {
            return new ClientDto
            {
                Id = id,
                ClientName = client.ClientName,
                Document = client.Document,
                Status = (int)client.Status
            };
        }
    }
}
