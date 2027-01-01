using BridgePattern.Abstractions.Order;
using BridgePattern.Abstractions.Payment;

namespace BridgePattern.Concreate.OrderType
{
    public class OnlineOrder : Order
    {
        public OnlineOrder(IPaymentMethod paymentMethod) : base(paymentMethod) { }
        public override void ProcessOrder(decimal amount)
        {
            Console.WriteLine("Online order is being processed...");
            _paymentMethod.Pay(amount);
        }
    }
}
