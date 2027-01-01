using BridgePattern.Abstractions.Payment;

namespace BridgePattern.Abstractions.Order
{
    public abstract class Order
    {
        protected IPaymentMethod _paymentMethod;
        protected Order(IPaymentMethod paymentMethod) => _paymentMethod = paymentMethod;

        public abstract void ProcessOrder(decimal amount);
    }
}
