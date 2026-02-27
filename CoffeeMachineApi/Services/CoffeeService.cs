using System.Globalization;
using System.Threading;

namespace CoffeeMachineApi.Services
{
    public class CoffeeService : ICoffeeService
    {
        private static int _counter = 0;
        private readonly IWeatherService _weatherService;

        public CoffeeService(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        public async Task<CoffeeResult> BrewCoffeeAsync()
        {
            var now = DateTimeOffset.Now;

            // requirements #3
            if (now.Month == 4 && now.Day == 1)
            {
                return new CoffeeResult { StatusCode = 418 };
            }

            var currentCount = Interlocked.Increment(ref _counter);

            // Every fifth call
            if (currentCount % 5 == 0)
            {
                return new CoffeeResult { StatusCode = 503};
            }

            string message = "Your piping hot coffee is ready";

            // Extra Credit: Weather check
            var temperature = await _weatherService.GetCurrentTemperatureAsync();
            if (temperature > 30)
            {
                message = "Your refreshing iced coffee is ready";
            }

            return new CoffeeResult
            {
                StatusCode = 200,
                Payload = new
                {
                    message,
                    prepared = now.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture)
                }
            };
        }
    }

    public class CoffeeResult
    {
        public int StatusCode { get; set; }
        public object? Payload { get; set; }
    }
}
