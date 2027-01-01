using BuilderDesignPattern.Abstractions.Builder;

namespace BuilderDesignPattern.Concreate.Builder;

public class BuilderBurger : IBuilderBurger<BuilderBurger>
{
    private Burger _burger = new();
    public BuilderBurger AddCheese()
    {
        _burger.HasCheese = true;
        return this;
    }

    public BuilderBurger AddPicles()
    {
        _burger.HasPicles = true;
        return this;
    }

    public BuilderBurger MakeDouble()
    {
        _burger.IsDouble = true;
        return this;
    }

    public BuilderBurger SetSauce(string sauce)
    {
        _burger.Sauce = sauce;
        return this;
    }

    public Burger Build()
    {
        var result = _burger;
        _burger = new Burger(); // Sonraki üretim önceki ürünü değiştirmez.
        return result;
    }
}

