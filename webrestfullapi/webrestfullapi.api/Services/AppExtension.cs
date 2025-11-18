using Serilog;
using Serilog.Formatting.Json;


namespace webrestfullapi.api.Services
{
    public static class AppExtension
    {
        public static void SeriLogConfiguration(this IHostBuilder hostBuilder)
        {
            hostBuilder.UseSerilog((context, loggerConfig) =>
            {
                loggerConfig.ReadFrom.Configuration(context.Configuration);

            });
        }

    }
}

