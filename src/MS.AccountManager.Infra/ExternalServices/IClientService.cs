using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;

namespace MS.AccountManager.Infra.ExternalServices
{
    public interface IClientService
    {
        Task<Response<bool>> CreateClientAsync(Client client, CancellationToken ct);
        Task<Response<Client>> UpdateClientAsync(Client client, CancellationToken ct);
        Task<Response<IEnumerable<Client>>> GetClientsAsync(int page, int pageSize, CancellationToken ct);
        Task<Response<Client>> GetClientByIdAsync(int id, CancellationToken ct);
        Task<Response<bool>> DeleteClientByIdAsync(int id, CancellationToken ct);
    }
}
