using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;

namespace MS.AccountManager.Domain.Interfaces
{
    public interface IClientService
    {
        Task<Response<bool>> CreateClientAsync(Client client, CancellationToken ct);
        Task<Response<ClientDto>> UpdateClientAsync(Client client, CancellationToken ct);
        Task<Response<PagedResult<ClientDto>>> GetClientsAsync(int page, int pageSize, CancellationToken ct);
        Task<Response<ClientDto>> GetClientByIdAsync(int id, CancellationToken ct);
        Task<Response<bool>> DeleteClientByIdAsync(int id, CancellationToken ct);
    }
}
