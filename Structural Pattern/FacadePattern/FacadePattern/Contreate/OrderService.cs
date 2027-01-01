using FacadePattern.Abstraction.Service;

namespace FacadePattern.Contreate
{
    public class OrderService : IOrderService
    {
        private readonly List<Product> _products = [];
        public void CreateOrder(List<Product> products)
        {
            _products.AddRange(products);
            Console.WriteLine("Orders created");
        }
    }
}
