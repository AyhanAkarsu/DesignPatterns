namespace FacadePattern.Abstraction.Service
{
    public interface IBasketService
    {
        void AddBasket(List<Product> products);
        void AddBasket(Product product);
        List<Product> GetBaskets();
    }
}
