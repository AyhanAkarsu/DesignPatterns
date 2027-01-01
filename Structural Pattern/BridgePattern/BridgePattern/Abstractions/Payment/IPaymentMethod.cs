namespace BridgePattern.Abstractions.Payment
{
    public interface IPaymentMethod
    {
        void Pay(decimal amount);
    }
}
