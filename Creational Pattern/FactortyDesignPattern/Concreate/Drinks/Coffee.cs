using FactortyMetodPattern.Abstracts.Drinks;

namespace FactortyMetodPattern.Concrate.Drinks
{
    public class Coffee : IDrink
    {
        public void Prepare()
        {
            Console.WriteLine("Coffee is being prepared: Coffee and hot water are being mixed.");
        }
    }
}
