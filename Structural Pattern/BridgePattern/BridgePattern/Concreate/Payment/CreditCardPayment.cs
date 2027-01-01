using BridgePattern.Abstractions.Payment;

namespace BridgePattern.Concreate.Payment
{
    public class CreditCardPayment : IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} $ with credit card");
        }
    }
}
