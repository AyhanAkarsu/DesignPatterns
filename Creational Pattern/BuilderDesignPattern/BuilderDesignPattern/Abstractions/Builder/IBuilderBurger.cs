using BuilderDesignPattern.Concreate;

namespace BuilderDesignPattern.Abstractions.Builder;
public interface IBuilderBurger<T> where T : class
{
    public T AddCheese();
    public T AddPicles();
    public T MakeDouble();
    public T SetSauce(string sauce);
    public Burger Build();
}

