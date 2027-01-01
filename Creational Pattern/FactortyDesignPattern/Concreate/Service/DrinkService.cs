using FactortyMetodPattern.Abstracts.Factory;
using FactortyMetodPattern.Abstracts.Service;
using FactortyMetodPattern.Concrate.Factory;

namespace FactortyMetodPattern.Concrete.Service
{
    public class DrinkService : IDrinkService
    {
        public string DrinkSelect(string type)
        {
            IDrinkFactory factory = type.ToLower() switch
            {
                "tea" => new TeaFactory(),
                "coffee" => new CoffeeFactory(),
                _ => throw new ArgumentException("Unknown beverage type")
            };

            var drink = factory.CreateDrink();
            drink.Prepare();

            return $"{type} prepared!";
        }
    }
}
