using DecoratorPattern.Abstraction;

namespace DecoratorPattern.Decorator
{
    public class LoggingDecorator : IProductService
    {
        private readonly IProductService _productService;
        public LoggingDecorator(IProductService productService) => _productService = productService;    
        public void SaveProduct(string productName)
        {
            Console.WriteLine($"Logging: Saving product '{productName}'...");
            _productService.SaveProduct( productName );
        }
    }
}
