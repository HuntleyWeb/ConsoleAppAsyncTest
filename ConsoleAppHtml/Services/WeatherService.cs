using ConsoleAppHtml.Models;
using System.Xml;

namespace ConsoleAppHtml.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IHttpClientFactory _clientFactory;
        public WeatherService(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<List<WeatherItem>> GetWeatherDataAsync()
        {
            var client = _clientFactory.CreateClient("WeatherFeed");

            var response = await client.GetAsync("public/data/PWSCache/WarningsRSS/Region/he");

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();

            return ReadWeatherItems(content);
        }

        private List<WeatherItem> ReadWeatherItems(string content)
        {
            var results = new List<WeatherItem>();

            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(content);

            var items = xmlDoc.SelectNodes("rss/channel/item");

            foreach(XmlNode item in items)
            {
                var title = item.SelectSingleNode("title");
                var desccription = item.SelectSingleNode("description");

                var weatherItem = new WeatherItem
                {
                    Title = title.InnerText,
                    Description = desccription.InnerText
                };

                results.Add(weatherItem);
            }

            return results;
        }
    }
}
