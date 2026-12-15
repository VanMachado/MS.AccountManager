using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MS.AccountManager.Crosscuting.Settings;

namespace MS.AccountManager.Infra.Database.Initializer
{
    public class DatabaseInitializer : IHostedService
    { 
        private readonly DatabaseSettings _options;

        public DatabaseInitializer(IOptions<DatabaseSettings> options)
        {
            _options = options.Value;
        }

        public async Task StartAsync(CancellationToken ct)
        {
            var builder = new SqlConnectionStringBuilder(_options.ConnectionString) { Pooling = false };
            var dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";
                        
            await using (var master = new SqlConnection(builder.ConnectionString))
            {
                await master.OpenAsync(ct);

                var safeName = dbName.Replace("]", "]]");
                await master.ExecuteAsync(new CommandDefinition(
                    $"IF DB_ID(@name) IS NULL CREATE DATABASE [{safeName}];",
                    new { name = dbName },
                    cancellationToken: ct));
            }
                        
            builder.InitialCatalog = dbName;

            await using var db = new SqlConnection(builder.ConnectionString);
            await db.OpenAsync(ct);

            await db.ExecuteAsync(new CommandDefinition(@"
            IF OBJECT_ID('dbo.Clients', 'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Clients
                (
                    Id         INT IDENTITY(1,1) PRIMARY KEY,
                    ClientName NVARCHAR(200) NOT NULL,
                    Document   NVARCHAR(20)  NOT NULL,
                    Status     INT           NOT NULL
                );

                CREATE UNIQUE INDEX UX_Clients_Document ON dbo.Clients (Document);
            END", cancellationToken: ct));
        }

        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
