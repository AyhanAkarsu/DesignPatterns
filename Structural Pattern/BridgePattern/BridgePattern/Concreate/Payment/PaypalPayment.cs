using BridgePattern.Abstractions.Payment;

namespace BridgePattern.Concreate.Payment
{
    public class PaypalPayment : IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} $ with paypal");
        }
    }
}
