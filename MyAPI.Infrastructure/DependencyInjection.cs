using Microsoft.Extensions.DependencyInjection;
using MyAPI.Infrastructure.Persistency;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MyAPI.Domain.Options;
using MyAPI.Application.Interfaces;
using MyAPI.Infrastructure.Repositories;

namespace MyAPI.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {
            services.AddDbContext<ApplicationDBContext>((serviceProvider, options) =>
                options.UseSqlServer(serviceProvider.GetRequiredService<IOptionsMonitor<ConnectionStringOptions>>()
                    .CurrentValue.DefaultConnection));

            services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            return services;
        }
    }
}
