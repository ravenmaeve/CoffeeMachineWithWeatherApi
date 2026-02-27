namespace CoffeeMachineApi.Services
{
    public interface ICoffeeService
    {
        Task<CoffeeResult> BrewCoffeeAsync();
    }
}
