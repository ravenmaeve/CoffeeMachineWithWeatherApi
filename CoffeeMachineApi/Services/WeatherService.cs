using System.Text.Json;

namespace CoffeeMachineApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<double> GetCurrentTemperatureAsync()
        {
            var response = await _httpClient.GetAsync(
                "https://api.openweathermap.org/data/2.5/weather?q=Manila&appid=5d3520cc88e2a237b4df2fbff0f64f2f&units=metric");

            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var doc = JsonDocument.Parse(json);

            return doc.RootElement
                      .GetProperty("main")
                      .GetProperty("temp")
                      .GetDouble();
        }
    }
}
