using ConsoleAppHtml.Models;

namespace ConsoleAppHtml.Services
{
    public interface IWeatherService
    {
        Task<List<WeatherItem>> GetWeatherDataAsync();
    }
}