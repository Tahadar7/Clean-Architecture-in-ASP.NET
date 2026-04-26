using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyAPI.Domain.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyAPI.Domain
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreDI(this IServiceCollection services, IConfiguration config)
        {
            services.Configure<ConnectionStringOptions>(config.GetSection(ConnectionStringOptions.SectionName));
            return services;
        }
    }
}
