namespace FacadePattern.Abstraction.Service
{
    public interface IProductService
    {
        void AddProduct(Product product);
        List<Product> GetProducts();
    }
}
