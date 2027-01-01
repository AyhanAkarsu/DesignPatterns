using FacadePattern.Abstraction.Decoder;
using FacadePattern.Abstraction.Service;

namespace FacadePattern.Decorator
{
    public class OrderValidationDecorator : IOrderValidationDecorator
    {
        private readonly IOrderService _orderService;
        public OrderValidationDecorator(IOrderService orderService) => _orderService = orderService;

        public bool CreateOrder(List<Product> products)
        {
            if(products == null || products.Count == 0)
            {
                Console.WriteLine("Add product to create an order");
                return false;
            }

            _orderService.CreateOrder(products);
            return true;
        }
    }
}
