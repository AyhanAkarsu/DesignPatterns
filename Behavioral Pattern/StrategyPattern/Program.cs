// Bir algoritma değiştirilebilir bir strateji olarak kapsüllenir.
var checkout = new Checkout(new RegularPrice());
if (checkout.Total(100m) != 100m) throw new Exception("Normal fiyat hatası");
checkout.Strategy = new DiscountPrice(0.20m);
if (checkout.Total(100m) != 80m) throw new Exception("İndirim hatası");
Console.WriteLine("Strategy: OK");

interface IPriceStrategy { decimal Calculate(decimal amount); }
sealed class RegularPrice : IPriceStrategy { public decimal Calculate(decimal amount) => amount; }
sealed class DiscountPrice(decimal rate) : IPriceStrategy
{
    public decimal Calculate(decimal amount) => amount * (1 - rate);
}
sealed class Checkout(IPriceStrategy strategy)
{
    public IPriceStrategy Strategy { get; set; } = strategy;
    public decimal Total(decimal amount) => Strategy.Calculate(amount);
}
