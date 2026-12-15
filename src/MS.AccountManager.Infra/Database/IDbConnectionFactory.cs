using System.Data.Common;

namespace MS.AccountManager.Infra.Database
{
    public interface IDbConnectionFactory
    {
        Task<DbConnection> CreateOpenConnectionAsync(CancellationToken ct = default);
    }
}
