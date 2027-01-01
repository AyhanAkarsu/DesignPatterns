using DecoratorPattern.Abstraction;

namespace DecoratorPattern.Contreate
{
    public class ProductService : IProductService
    {
        private readonly List<string> _products = [];    
        public void SaveProduct(string productName)
        {
            _products.Add(productName);
            Console.WriteLine($"Product '{productName}' saved to database.");
        }
    }
}
