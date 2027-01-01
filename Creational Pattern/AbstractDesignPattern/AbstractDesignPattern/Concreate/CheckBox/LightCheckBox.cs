using AbstractFactoryDesignPattern.Abstracts.Gui;

namespace AbstractFactoryDesignPattern.Concrete.CheckBox
{
    public class LightCheckBox : ICheckBox
    {
        public void Check()
        {
            Console.WriteLine("Light theme checkBox checked.");
        }
    }
}
