using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;

namespace MS.AccountManager.Domain.Interfaces
{
    public interface IClientRepository
    {
        Task<bool> CreateClientAsync(Client client, CancellationToken ct);
        Task<Client?> UpdateClientAsync(Client client, CancellationToken ct);
        Task<PagedResult<Client>> GetClientsAsync(int page, int pageSize, CancellationToken ct);
        Task<Client?> GetClientByIdAsync(int id, CancellationToken ct);
        Task<bool> DeleteClientByIdAsync(int id, CancellationToken ct);
    }
}
