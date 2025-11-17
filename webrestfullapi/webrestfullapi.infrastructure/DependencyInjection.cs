using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webrestfullapi.domain.Interfaces;
using webrestfullapi.domain.Options;
using webrestfullapi.infrastructure.Repositories;

namespace webrestfullapi.infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructureDI(this IServiceCollection services)
        {

            services.AddDbContext<ApiDbContext>((provider, options) =>
            {
                options.UseSqlServer(provider.GetRequiredService<IOptionsSnapshot<ConnectionStringOptions>>().Value.DefaultConnection);

            });

            services.AddScoped<IProductRepository, ProductRepository>();


            return services;
        }

    }
}
