using CoffeeMachineApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeMachineApi.Controllers
{
    [ApiController]
    [Route("/brew-coffee")]
    public class CoffeeController : ControllerBase
    {
        private readonly ICoffeeService _coffeeService;

        public CoffeeController(ICoffeeService coffeeService)
        {
            _coffeeService = coffeeService;
        }

        [HttpGet]
        public async Task<IActionResult> Brew()
        {
            var result = await _coffeeService.BrewCoffeeAsync();

            if (result.StatusCode == 418)
                return StatusCode(418);

            if (result.StatusCode == 503)
                return StatusCode(503,null);

            return Ok(result.Payload);
        }
    }
}
