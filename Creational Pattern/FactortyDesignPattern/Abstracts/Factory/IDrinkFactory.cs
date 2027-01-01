using FactortyMetodPattern.Abstracts.Drinks;

namespace FactortyMetodPattern.Abstracts.Factory
{
    public interface IDrinkFactory
    {
        IDrink CreateDrink();
    }
}
