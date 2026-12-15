using Dapper;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MS.AccountManager.Crosscuting.Settings;
using System.Data.Common;

namespace MS.AccountManager.Infra.Database.WarmUp
{
    public class ConnectionPoolWarmUpService : IHostedService
    {
        private readonly IDbConnectionFactory _factory;
        private readonly DatabaseSettings _options;
        private readonly ILogger<ConnectionPoolWarmUpService> _logger;

        public ConnectionPoolWarmUpService(
            IDbConnectionFactory factory,
            IOptions<DatabaseSettings> options,
            ILogger<ConnectionPoolWarmUpService> logger)
        {
            _factory = factory;
            _options = options.Value;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            var count = _options.WarmUpConnections;
            
            if (count <= 0)
                return;

            _logger.LogInformation($"Aquecendo o pool com {count} conexões...");

            var connections = new List<DbConnection>(count);

            try
            {                
                var tasks = Enumerable.Range(0, count)
                    .Select(_ => _factory.CreateOpenConnectionAsync(cancellationToken))
                    .ToArray();

                connections.AddRange(await Task.WhenAll(tasks));
                                
                await Task.WhenAll(connections.Select(c =>
                    c.ExecuteScalarAsync<int>(new CommandDefinition("SELECT 1", cancellationToken: cancellationToken))));

                _logger.LogInformation("Pool aquecido com sucesso.");
            }
            catch (Exception ex)
            {                
                _logger.LogWarning(ex, "Não foi possível aquecer o pool completamente.");
            }
            finally
            {                
                foreach (var connection in connections)
                    await connection.DisposeAsync();
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
