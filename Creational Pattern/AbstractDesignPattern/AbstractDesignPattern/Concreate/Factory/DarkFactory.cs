using AbstractFactoryDesignPattern.Abstracts.Factory;
using AbstractFactoryDesignPattern.Abstracts.Gui;
using AbstractFactoryDesignPattern.Concrete.Button;
using AbstractFactoryDesignPattern.Concrete.CheckBox;

namespace AbstractFactoryDesignPattern.Concrete.Factory
{
    public class DarkFactory : IGuiFactory
    {
        public IButton CreateButton() => new DarkButton();

        public ICheckBox CreateCheckBox() => new DarkCheckBox();
    }
}
