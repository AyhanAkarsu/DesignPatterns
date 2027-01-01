// Birbiriyle uyumlu açık/koyu tema bileşenleri üretir.
using AbstractFactoryDesignPattern.Concrete.Service;
// Aynı tema ailesine ait bileşenleri birlikte üret.
var factory = new FactoryService();
if (factory.SelectTheme("dark") != "dark theme implemented." ||
    factory.SelectTheme("light") != "light theme implemented.")
    throw new Exception("Tema seçimi hatalı.");
Console.WriteLine("Abstract Factory: OK");
