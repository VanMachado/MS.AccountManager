using MS.AccountManager.Domain.Entities;

namespace MS.AccountManager.Infra.ExternalServices
{
    public interface IClientRepository
    {
        Task<bool> CreateClientAsync(Client client);
        Task<Client> UpdateClientAsync(Client client);
        Task<IEnumerable<Client>> GetClientsAsync();
        Task<Client> GetClientByIdAsync(int id);
        Task<bool> DeleteClientByIdAsync(int id);
    }
}
