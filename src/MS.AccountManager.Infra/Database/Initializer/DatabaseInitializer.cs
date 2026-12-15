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
        private readonly IHostEnvironment _environment;

        public DatabaseInitializer(IOptions<DatabaseSettings> options, IHostEnvironment environment)
        {
            _options = options.Value;
            _environment = environment;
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

            if (_environment.IsDevelopment())
                await SeedAsync(db, ct);
        }

        private static async Task SeedAsync(SqlConnection db, CancellationToken ct)
        {
            await db.ExecuteAsync(new CommandDefinition(@"
            IF NOT EXISTS (SELECT 1 FROM dbo.Clients)
            BEGIN
                INSERT INTO dbo.Clients (ClientName, Document, Status)
                VALUES
                    (N'Ana Souza',        N'00000000001', 1),
                    (N'Bruno Lima',       N'00000000002', 1),
                    (N'Carla Menezes',    N'00000000003', 1),
                    (N'Diego Ferreira',   N'00000000004', 1),
                    (N'Elisa Rocha',      N'00000000005', 1);
            END", cancellationToken: ct));
        }

        public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
    }
}
