using DecoratorPattern.Abstraction;

namespace DecoratorPattern.Decorator
{
    public class ValidationDecorator : IProductService
    {
        private readonly IProductService _productService;
        public ValidationDecorator(IProductService productService) => _productService = productService;
        public void SaveProduct(string productName)
        {
            if(string.IsNullOrWhiteSpace(productName))
            {
                Console.WriteLine("Validation Failed: Product name cannot be empty!");
                return;
            }

            _productService.SaveProduct(productName);
        }
    }
}
