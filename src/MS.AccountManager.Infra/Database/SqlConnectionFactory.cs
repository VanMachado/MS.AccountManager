using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using MS.AccountManager.Crosscuting.Settings;
using System.Data.Common;


namespace MS.AccountManager.Infra.Database
{
    public class SqlConnectionFactory : IDbConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(IOptions<DatabaseSettings> options)
        {            
            var builder = new SqlConnectionStringBuilder(options.Value.ConnectionString)
            {
                Pooling = true
            };

            _connectionString = builder.ConnectionString;
        }

        public async Task<DbConnection> CreateOpenConnectionAsync(CancellationToken ct = default)
        {
            var connection = new SqlConnection(_connectionString);

            try
            {               
                await connection.OpenAsync(ct);

                return connection;
            }
            catch
            {
                await connection.DisposeAsync();
                throw;
            }
        }
    }
}
