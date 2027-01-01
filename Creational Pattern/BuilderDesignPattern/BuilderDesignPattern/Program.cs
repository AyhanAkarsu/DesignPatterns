// Bir hamburgeri adım adım oluşturur; ardışık üretimlerde nesneler bağımsız kalır.
using BuilderDesignPattern.Concreate;
using BuilderDesignPattern.Concreate.Builder;

BuilderBurger builder = new();

Burger burger = builder
    .MakeDouble()
    .AddCheese()
    .AddPicles()
    .SetSauce("ketchup")
    .Build();

Console.WriteLine(burger);
var second = builder.SetSauce("mustard").Build();
if (ReferenceEquals(burger, second) || burger.Sauce != "ketchup" || second.Sauce != "mustard" || second.HasCheese)
    throw new Exception("Builder nesne ayrımı hatalı.");
Console.WriteLine("Builder: OK");
