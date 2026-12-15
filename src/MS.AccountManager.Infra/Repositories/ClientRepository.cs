using Dapper;
using Microsoft.Extensions.Caching.Memory;
using MS.AccountManager.Crosscuting.Constatnts;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;
using MS.AccountManager.Domain.Interfaces;
using MS.AccountManager.Infra.Database;

namespace MS.AccountManager.Infra.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly IDbConnectionFactory _factory;
        private readonly IMemoryCache _cache;

        private static readonly MemoryCacheEntryOptions CacheOptions = new()
        {
            SlidingExpiration = TimeSpan.FromMinutes(10),
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1)
        };

        public ClientRepository(IDbConnectionFactory factory, IMemoryCache cache)
        {
            _factory = factory;
            _cache = cache;
        }

        public async Task<bool> CreateClientAsync(Client client, CancellationToken ct)
        {
            await using var connection = await _factory.CreateOpenConnectionAsync(ct);

            var newId = await connection.ExecuteScalarAsync<int?>(
                new CommandDefinition(ClientQueries.Create, client, cancellationToken: ct));

            if (newId is null or <= 0)
                return false;

            client.Id = newId.Value;
            _cache.Set(newId.Value, client, CacheOptions);

            return true;
        }

        public async Task<Client?> UpdateClientAsync(Client client, CancellationToken ct)
        {
            await using var connection = await _factory.CreateOpenConnectionAsync(ct);

            var updated = await connection.QuerySingleOrDefaultAsync<Client>(
                new CommandDefinition(ClientQueries.Update, client, cancellationToken: ct));

            if (updated is null)
            {
                _cache.Remove(client.Id);
                return null;
            }

            client.Id = updated.Id;
            _cache.Set(client.Id, client, CacheOptions);

            return updated;
        }

        public async Task<Client?> GetClientByIdAsync(int id, CancellationToken ct)
        {
            if (_cache.TryGetValue(id, out Client? cached))
                return cached;


            await using var connection = await _factory.CreateOpenConnectionAsync(ct);

            var client = await connection.QuerySingleOrDefaultAsync<Client>(
                new CommandDefinition(ClientQueries.GetById, new { Id = id }, cancellationToken: ct));

            if (client is not null)
                _cache.Set(id, client, CacheOptions);

            return client;
        }

        public async Task<PagedResult<Client>> GetClientsAsync(
            int page,
            int pageSize,
            CancellationToken ct)
        {
            if (page < 1)
                throw new ArgumentOutOfRangeException(nameof(page), "A página deve ser maior que zero.");

            if (pageSize < 1 || pageSize > 100)
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    "O tamanho da página deve estar entre 1 e 100.");

            var offset = (long)(page - 1) * pageSize;

            await using var connection = await _factory.CreateOpenConnectionAsync(ct);

            using var results = await connection.QueryMultipleAsync(
                new CommandDefinition(
                    ClientQueries.GetAll,
                    new
                    {
                        Offset = offset,
                        PageSize = pageSize
                    }, cancellationToken: ct));

            var totalCount = await results.ReadSingleAsync<long>();
            var clients = (await results.ReadAsync<Client>()).ToList();            

            foreach (var client in clients)
                _cache.Set(client.Id, client, CacheOptions);

            return new PagedResult<Client>(
                clients,
                page,
                pageSize,
                totalCount);
        }

        public async Task<bool> DeleteClientByIdAsync(int id, CancellationToken ct)
        {
            await using var connection = await _factory.CreateOpenConnectionAsync(ct);

            var rows = await connection.ExecuteAsync(
                new CommandDefinition(ClientQueries.DeleteById, new { Id = id }, cancellationToken: ct));

            if (rows > 0)
                _cache.Remove(id);

            return rows > 0;
        }
    }
}
