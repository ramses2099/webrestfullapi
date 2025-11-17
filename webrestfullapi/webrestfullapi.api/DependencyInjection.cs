using webrestfullapi.api;
using webrestfullapi.application;
using webrestfullapi.infrastructure;
using webrestfullapi.domain;



namespace webrestfullapi.api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApiDI(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddApplicationDI().AddInfrastructureDI().AddDomainDI(configuration);


            return services;
        }
    }
}
