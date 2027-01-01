using AbstractFactoryDesignPattern.Abstracts.Gui;

namespace AbstractFactoryDesignPattern.Concrete.Button
{
    internal class LightButton : IButton
    {
        public void Render()
        {
            Console.WriteLine("Light theme button rendered.");
        }
    }
}
