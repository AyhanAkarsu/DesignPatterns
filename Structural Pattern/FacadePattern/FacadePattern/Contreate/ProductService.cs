using FacadePattern.Abstraction.Service;

namespace FacadePattern.Contreate
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _product = [];
        public void AddProduct(Product product)
        {
            _product.Add(product);
            Console.WriteLine("Product added");
        }

        public List<Product> GetProducts()
        {
            return _product;
        }
    }
}
