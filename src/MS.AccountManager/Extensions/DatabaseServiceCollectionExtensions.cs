using MS.AccountManager.Crosscuting.Settings;
using MS.AccountManager.Infra.Database;
using MS.AccountManager.Infra.Database.Initializer;
using MS.AccountManager.Infra.Database.WarmUp;

namespace MS.AccountManager.API.Extensions
{
    public static class DatabaseServiceCollectionExtensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<DatabaseSettings>()
                .Bind(configuration.GetSection(DatabaseSettings.SectionName))
                .Validate(o => !string.IsNullOrWhiteSpace(o.ConnectionString), "Connection string não configurada.")
                .ValidateOnStart();

            services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
            services.AddHostedService<DatabaseInitializer>();
            services.AddHostedService<ConnectionPoolWarmUpService>();

            return services;
        }
    }
}
