using AbstractFactoryDesignPattern.Abstracts.Gui;

namespace AbstractFactoryDesignPattern.Concrete.Button
{
    public class DarkButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Dark theme button rendered.");
        }
    }
}
