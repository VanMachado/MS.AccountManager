using MS.AccountManager.Application.ExternalServices;
using MS.AccountManager.Domain.Interfaces;
using MS.AccountManager.Infra.Repositories;

namespace MS.AccountManager.API.Extensions
{
    public static class ServiceBuilderInjectionExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddControllers();

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
            services.AddMemoryCache();

            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IClientService, ClientService>(); 

            return services;
        }
    }
}
