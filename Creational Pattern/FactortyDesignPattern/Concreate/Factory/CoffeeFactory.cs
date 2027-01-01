using FactortyMetodPattern.Abstracts.Drinks;
using FactortyMetodPattern.Abstracts.Factory;
using FactortyMetodPattern.Concrate.Drinks;

namespace FactortyMetodPattern.Concrate.Factory
{
    public class CoffeeFactory : IDrinkFactory
    {
        public IDrink CreateDrink()
        {
            return new Coffee();
        }
    }
}
