using BridgePattern.Abstractions.Order;
using BridgePattern.Abstractions.Payment;

namespace BridgePattern.Concreate.OrderType
{
    public class MobileOrder : Order
    {
        public MobileOrder(IPaymentMethod paymentMethod) : base(paymentMethod) { }
        public override void ProcessOrder(decimal amount)
        {
            Console.WriteLine("Mobile order is being processed...");
            _paymentMethod.Pay(amount);
        }
    }
}
