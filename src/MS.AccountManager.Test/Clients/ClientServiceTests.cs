using Microsoft.Extensions.Logging;
using Moq;
using MS.AccountManager.Application.ExternalServices;
using MS.AccountManager.Crosscuting.Constatnts;
using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;
using MS.AccountManager.Domain.Enums;
using MS.AccountManager.Domain.Interfaces;

namespace MS.AccountManager.Test.Clients
{
    public class ClientServiceTests
    {
        private readonly Mock<IClientRepository> _repository = new();
        private readonly Mock<ILogger<ClientService>> _logger = new();
        private readonly ClientService _service;

        public ClientServiceTests()
        {
            _service = new ClientService(_repository.Object, _logger.Object);
        }

        [Fact]
        public async Task CreateClientAsync_WhenRepositoryCreatesClient_ReturnsSuccess()
        {
            var client = CreateClient();
            using var cts = new CancellationTokenSource();
            var ct = cts.Token;

            _repository
                .Setup(r => r.CreateClientAsync(client, ct))
                .ReturnsAsync(true);

            var result = await _service.CreateClientAsync(client, ct);

            Assert.True(result.IsSuccess);
            Assert.True(result.Value);
            Assert.Null(result.Error);
            _repository.Verify(r => r.CreateClientAsync(client, ct), Times.Once);
        }

        [Fact]
        public async Task CreateClientAsync_WhenRepositoryReturnsFalse_ReturnsInvalidParametersFailure()
        {
            var client = CreateClient();
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.CreateClientAsync(client, ct))
                .ReturnsAsync(false);

            var result = await _service.CreateClientAsync(client, ct);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCatalog.InvalidParameters.Code, result.Error?.Code);
            _repository.Verify(r => r.CreateClientAsync(client, ct), Times.Once);
        }

        [Fact]
        public async Task UpdateClientAsync_WhenRepositoryReturnsUpdatedClient_ReturnsSuccess()
        {
            var client = CreateClient(id: 7);
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.UpdateClientAsync(client, ct))
                .ReturnsAsync(client);

            var result = await _service.UpdateClientAsync(client, ct);

            Assert.True(result.IsSuccess);
            Assert.IsType<ClientDto>(result.Value);
            Assert.Null(result.Error);
            _repository.Verify(r => r.UpdateClientAsync(client, ct), Times.Once);
        }

        [Fact]
        public async Task UpdateClientAsync_WhenRepositoryReturnsNull_ReturnsClientNotFoundFailure()
        {
            var client = CreateClient(id: 404);
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.UpdateClientAsync(client, ct))
                .ReturnsAsync((Client?)null);

            var result = await _service.UpdateClientAsync(client, ct);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.Equal(ErrorCatalog.ClientNotFound.Code, result.Error?.Code);
            _repository.Verify(r => r.UpdateClientAsync(client, ct), Times.Once);
        }

        [Fact]
        public async Task GetClientsAsync_WhenRepositoryReturnsClients_ReturnsPagedSuccess()
        {
            const int page = 2;
            const int pageSize = 10;
            var ct = CancellationToken.None;
            var clients = new List<Client> { CreateClient(id: 21), CreateClient(id: 22) };
            var pageResult = new PagedResult<Client>(clients, page, pageSize, TotalCount: 25);

            _repository
                .Setup(r => r.GetClientsAsync(page, pageSize, ct))
                .ReturnsAsync(pageResult);

            var result = await _service.GetClientsAsync(page, pageSize, ct);

            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Equal(page, result.Value.Page);
            Assert.Equal(pageSize, result.Value.PageSize);
            Assert.Equal(25, result.Value.TotalCount);
            Assert.Equal(3, result.Value.TotalPages);            
            _repository.Verify(r => r.GetClientsAsync(page, pageSize, ct), Times.Once);
        }

        [Fact]
        public async Task GetClientsAsync_WhenPageIsEmpty_CurrentServiceReturnsClientNotFoundFailure()
        {
            const int page = 3;
            const int pageSize = 10;
            var ct = CancellationToken.None;
            var emptyPage = new PagedResult<Client>(Array.Empty<Client>().ToList(), page, pageSize, TotalCount: 20);

            _repository
                .Setup(r => r.GetClientsAsync(page, pageSize, ct))
                .ReturnsAsync(emptyPage);

            var result = await _service.GetClientsAsync(page, pageSize, ct);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.Equal(ErrorCatalog.ClientNotFound.Code, result.Error?.Code);
            _repository.Verify(r => r.GetClientsAsync(page, pageSize, ct), Times.Once);
        }

        [Fact]
        public async Task GetClientByIdAsync_WhenClientExists_ReturnsSuccess()
        {
            const int id = 12;
            var ct = CancellationToken.None;
            var client = CreateClient(id);

            _repository
                .Setup(r => r.GetClientByIdAsync(id, ct))
                .ReturnsAsync(client);

            var result = await _service.GetClientByIdAsync(id, ct);

            Assert.True(result.IsSuccess);            
            Assert.Null(result.Error);
            _repository.Verify(r => r.GetClientByIdAsync(id, ct), Times.Once);
        }

        [Fact]
        public async Task GetClientByIdAsync_WhenClientDoesNotExist_ReturnsClientNotFoundFailure()
        {
            const int id = 404;
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.GetClientByIdAsync(id, ct))
                .ReturnsAsync((Client?)null);

            var result = await _service.GetClientByIdAsync(id, ct);

            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.Equal(ErrorCatalog.ClientNotFound.Code, result.Error?.Code);
            _repository.Verify(r => r.GetClientByIdAsync(id, ct), Times.Once);
        }

        [Fact]
        public async Task DeleteClientByIdAsync_WhenRepositoryDeletesClient_ReturnsSuccess()
        {
            const int id = 19;
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.DeleteClientByIdAsync(id, ct))
                .ReturnsAsync(true);

            var result = await _service.DeleteClientByIdAsync(id, ct);

            Assert.True(result.IsSuccess);
            Assert.True(result.Value);
            Assert.Null(result.Error);
            _repository.Verify(r => r.DeleteClientByIdAsync(id, ct), Times.Once);
        }

        [Fact]
        public async Task DeleteClientByIdAsync_WhenRepositoryReturnsFalse_CurrentServiceReturnsInvalidParametersFailure()
        {
            const int id = 404;
            var ct = CancellationToken.None;

            _repository
                .Setup(r => r.DeleteClientByIdAsync(id, ct))
                .ReturnsAsync(false);

            var result = await _service.DeleteClientByIdAsync(id, ct);

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCatalog.InvalidParameters.Code, result.Error?.Code);
            _repository.Verify(r => r.DeleteClientByIdAsync(id, ct), Times.Once);
        }

        private static Client CreateClient(int id = 1) => new()
        {
            Id = id,
            ClientName = "Cliente de teste",
            Document = "00000000000",
            Status = AccountStatus.ACTIVE
        };

        private static ClientDto CreateClientDto(int id = 1) => new()
        {
            Id = id,
            ClientName = "Cliente de teste",
            Document = "00000000000",
            Status = 0
        };
    }
}
