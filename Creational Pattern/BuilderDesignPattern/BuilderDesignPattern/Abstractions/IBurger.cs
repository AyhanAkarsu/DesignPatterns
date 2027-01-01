namespace BuilderDesignPattern.Abstractions
{
    public interface IBurger
    {
        bool HasCheese { get; set; }
        bool HasPicles { get; set;}
        bool IsDouble {  get; set; }
        string Sauce { get; set; }
    }
}
