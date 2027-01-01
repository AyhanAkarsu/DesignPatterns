// İçecek üretimini ilgili fabrika sınıfına devreder.
using FactortyMetodPattern.Concrete.Service;
// Üretim kararını ilgili içecek fabrikasına devret.
var service = new DrinkService();
if (service.DrinkSelect("tea") != "tea prepared!" ||
    service.DrinkSelect("coffee") != "coffee prepared!")
    throw new Exception("İçecek seçimi hatalı.");
try { service.DrinkSelect("unknown"); throw new InvalidOperationException("Geçersiz tür kabul edildi."); }
catch (ArgumentException) { }
Console.WriteLine("Factory Method: OK");
