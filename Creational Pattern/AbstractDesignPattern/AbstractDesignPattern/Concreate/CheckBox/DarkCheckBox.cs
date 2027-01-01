using AbstractFactoryDesignPattern.Abstracts.Gui;

namespace AbstractFactoryDesignPattern.Concrete.CheckBox
{
    public class DarkCheckBox : ICheckBox
    {
        public void Check()
        {
            Console.WriteLine("Dark theme checkBox checked.");
        }
    }
}
