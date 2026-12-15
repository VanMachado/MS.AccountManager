using Microsoft.Extensions.Logging;
using MS.AccountManager.Crosscuting.Constatnts;
using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;
using MS.AccountManager.Domain.Interfaces;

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

        public async Task<Response<ClientDto>> UpdateClientAsync(Client client, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Atualizacao do cliente iniciada");

            var result = await _clientRepository.UpdateClientAsync(client, ct);

            if (result is null)
            {
                _logger.LogError("[ONBOARDING] - Atualizacao do cliente nao finalizada");
                return Response<ClientDto>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation("[ONBOARDING] - Atualizacao do cliente finalizada com sucesso");
            return Response<ClientDto>.Success(Client.Build(result, client.Id));
        }

        public async Task<Response<PagedResult<ClientDto>>> GetClientsAsync(int page, int pageSize, CancellationToken ct)
        {
            _logger.LogInformation($"[ONBOARDING] - Obtencao de lista de clientes iniciada - Pagina: {page} - Tamanho: {pageSize}");

            var result = await _clientRepository.GetClientsAsync(page, pageSize, ct);

            if (result.Items.Count < 1)
            {
                _logger.LogWarning("[ONBOARDING] - Obtencao de lista de clientes nao retornou nenhum registro");
                return Response<PagedResult<ClientDto>>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation($"[ONBOARDING] - Obtencao de lista de clientes finalizada com sucesso");            
            return Response<PagedResult<ClientDto>>.Success(ToClientPageDto(result, page, pageSize));
        }

        public async Task<Response<ClientDto>> GetClientByIdAsync(int id, CancellationToken ct)
        {
            _logger.LogInformation("[ONBOARDING] - Obtencao de cliente iniciada");

            var result = await _clientRepository.GetClientByIdAsync(id, ct);

            if (result is null)
            {
                _logger.LogError("[ONBOARDING] - Obtencao de cliente mal sucedida");
                return Response<ClientDto>.Failure(ErrorCatalog.ClientNotFound);
            }

            _logger.LogInformation("[ONBOARDING] - Obtencao de cliente finalizada com sucesso");
            return Response<ClientDto>.Success(Client.Build(result, result.Id));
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

        private PagedResult<ClientDto> ToClientPageDto(PagedResult<Client> clientPage, int page, int pageSize)
        {
            List<ClientDto> clientList = [];

            foreach (var client in clientPage.Items)
                clientList.Add(Client.Build(client, client.Id));

            return new PagedResult<ClientDto>(
                clientList,
                page,
                pageSize,
                clientPage.TotalCount);            
        }
    }
}
