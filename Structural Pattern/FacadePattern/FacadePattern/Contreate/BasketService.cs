using FacadePattern.Abstraction.Service;

namespace FacadePattern.Contreate
{
    public class BasketService : IBasketService
    {
        private readonly List<Product> _products = [];

        public void AddBasket(List<Product> products)
        {
           _products.AddRange(products);
            Console.WriteLine("Products added in basket");
        }

        public void AddBasket(Product product)
        {
            _products.Add(product);
            Console.WriteLine("Product added in basket");
        }

        public List<Product> GetBaskets()
        {
            return _products;
        }
    }
}
