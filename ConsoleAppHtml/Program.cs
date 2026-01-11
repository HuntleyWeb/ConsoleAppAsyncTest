// See https://aka.ms/new-console-template for more information
using ConsoleAppHtml;
using ConsoleAppHtml.Services;
using Microsoft.Extensions.DependencyInjection;



public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Reading Weather....");

        var serviceProvider = ServiceInitializer.Initialize();

        await ReadAndDisplayWeatherAsync(serviceProvider);

        Console.WriteLine("Done");
        Console.ReadLine();
    }

    private static async Task ReadAndDisplayWeatherAsync(ServiceProvider serviceProvider)
    {
        var weatherService = serviceProvider.GetRequiredService<IWeatherService>();

        var weather = await weatherService.GetWeatherDataAsync();

        Console.WriteLine("Finished Reading Weather...");

        if (weather.Count > 0)
        {
            foreach (var weatherItem in weather)
            {
                Console.WriteLine($"{weatherItem.Description}");
            }
        }
    }
}

