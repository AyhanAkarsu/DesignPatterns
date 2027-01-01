using BuilderDesignPattern.Abstractions;

namespace BuilderDesignPattern.Concreate
{
    public class Burger : IBurger
    {
        public bool HasCheese { get; set; }
        public bool HasPicles { get; set; }
        public bool IsDouble { get; set; }
        public string Sauce { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"Burger: {(IsDouble ? "Double" : "Single")}" +
                   $"{(HasCheese ? "Cheesy" : "Cheeseless")}" +
                   $"{ (HasPicles ? "Pickled" : "without pickle")}" +
                   $"Souce: {Sauce}"; 
        }
    }
}
