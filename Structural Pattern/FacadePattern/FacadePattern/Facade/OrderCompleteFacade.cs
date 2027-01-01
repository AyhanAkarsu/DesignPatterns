using FacadePattern.Abstraction.Facade;
using FacadePattern.Abstraction.Service;
using FacadePattern.Contreate;
using FacadePattern.Decorator;

namespace FacadePattern.Facade
{
    public class OrderCompleteFacade : IOrderCompleteFacade
    {
        private readonly BasketService _basketService;
        private readonly IOrderService _orderService;
        private readonly OrderValidationDecorator _orderValidationDecorator;
        private readonly MailService _mailService;


        public OrderCompleteFacade(BasketService basketService) 
        {
            _basketService = basketService;
            _orderService = new OrderService();
            _orderValidationDecorator = new OrderValidationDecorator(_orderService);
            _mailService = new MailService();
        }

        public void Complete()
        {
            List<Product> products = _basketService.GetBaskets();
            bool state = _orderValidationDecorator.CreateOrder(products);
            if (state)
            {
                _mailService.SendMail();
            }
            else
            {
                Console.WriteLine("Error!!!");
            }

        }
    }
}
