namespace FacadePattern.Abstraction.Service
{
    public interface IOrderService
    {
        void CreateOrder(List<Product> products);
    }
}
