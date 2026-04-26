using MyAPI.Application;
using MyAPI.Domain;
using MyAPI.Infrastructure;

namespace MyAPI.API
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAPIDI(this IServiceCollection services, IConfiguration config)
        {
            services.AddCoreDI(config);
            services.AddApplicationDI();
            services.AddInfrastructureDI();
            return services;
        }
    }
}
