using ConsoleAppHtml.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConsoleAppHtml
{
    public static class ServiceInitializer
    {
        public static ServiceProvider Initialize()
        {
            var builder = new ConfigurationBuilder()
                .AddEnvironmentVariables();

            var configuration = builder.Build();
            var services = new ServiceCollection()
                .AddLogging();

            services.AddHttpClient("WeatherFeed", client =>
            {
                client.BaseAddress = new Uri("https://www.metoffice.gov.uk/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                
            });

            services.AddSingleton<IWeatherService, WeatherService>();

            return services.BuildServiceProvider();
        }
    }
}
