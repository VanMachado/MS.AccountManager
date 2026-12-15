using Microsoft.Extensions.Logging;
using MS.AccountManager.Crosscuting.Constatnts;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;
using MS.AccountManager.Infra.ExternalServices;

namespace MS.AccountManager.Application.ExternalServices
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private readonly ILogger<ClientService> _logger;

        public ClientService(
            IClientRepository clientRepository,
            ILogger<ClientService> logger)
        {
            _clientRepository = clientRepository;
            _logger = logger;
        }

        public async Task<Response<bool>> CreateClientAsync(Client client, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Criacao do cliente iniciada");

            var result = await _clientRepository.CreateClientAsync(client, ct);

            if (!result)
            {
                _logger.LogError("[ONBOARDING] - Criacao do cliente nao finalizada");
                return Response<bool>.Failure(ErrorCatalog.InvalidParameters);
            }

            _logger.LogInformation("[ONBOARDING] - Criacao do cliente finalizada com sucesso");
            return Response<bool>.Success(result);
        }

        public async Task<Response<Client>> UpdateClientAsync(Client client, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Atualizacao do cliente iniciada");

            var result = await _clientRepository.UpdateClientAsync(client, ct);

            if (result is null)
            {
                _logger.LogError("[ONBOARDING] - Atualizacao do cliente nao finalizada");
                return Response<Client>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation("[ONBOARDING] - Atualizacao do cliente finalizada com sucesso");
            return Response<Client>.Success(result);
        }

        public async Task<Response<PagedResult<Client>>> GetClientsAsync(int page, int pageSize, CancellationToken ct)
        {
            _logger.LogInformation($"[ONBOARDING] - Obtencao de lista de clientes iniciada - Pagina: {page} - Tamanho: {pageSize}");

            var result = await _clientRepository.GetClientsAsync(page, pageSize, ct);

            if (result.Items.Count < 1)
            {
                _logger.LogWarning("[ONBOARDING] - Obtencao de lista de clientes nao retornou nenhum registro");
                return Response<PagedResult<Client>>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation($"[ONBOARDING] - Obtencao de lista de clientes finalizada com sucesso");
            return Response<PagedResult<Client>>.Success(result);
        }

        public async Task<Response<Client>> GetClientByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Obtencao de cliente iniciada");

            var result = await _clientRepository.GetClientByIdAsync(id, ct);

            if (result is null)
            {
                _logger.LogError("[ONBOARDING] - Obtencao de cliente mal sucedida");
                return Response<Client>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation("[ONBOARDING] - Obtencao de cliente finalizada com sucesso");
            return Response<Client>.Success(result);
        }

        public async Task<Response<bool>> DeleteClientByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Delecao de cliente iniciada");

            var result = await _clientRepository.DeleteClientByIdAsync(id, ct);

            if (!result)
            {
                _logger.LogError("[ONBOARDING] - Delecao de cliente mal sucedida");
                return Response<bool>.Failure(ErrorCatalog.InvalidParameters);
            }

            _logger.LogInformation("[ONBOARDING] - Delecao de cliente finalizada com sucesso");
            return Response<bool>.Success(result);
        }
    }
}
