// Eşzamanlı erişimlerde tek nesne örneğini korur.
using SingletenDesignPattern;
// Farklı çağrıların aynı nesneyi kullandığını doğrula.
var first = Database.Instance;
var second = Database.Instance;
if (!ReferenceEquals(first, second)) throw new Exception("Birden fazla örnek üretildi.");
Parallel.For(0, 16, _ => { if (!ReferenceEquals(first, Database.Instance)) throw new Exception("Eşzamanlı erişim hatası."); });
first.Query("SELECT 1");
Console.WriteLine("\nSingleton: OK");
