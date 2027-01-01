using FactortyMetodPattern.Abstracts.Drinks;
using FactortyMetodPattern.Abstracts.Factory;
using FactortyMetodPattern.Concrate.Drinks;

namespace FactortyMetodPattern.Concrate.Factory
{
    public class TeaFactory : IDrinkFactory
    {
        public IDrink CreateDrink()
        {
            return new Tea();
        }
    }
}
