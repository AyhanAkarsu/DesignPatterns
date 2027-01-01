using AbstractFactoryDesignPattern.Abstracts.Factory;
using AbstractFactoryDesignPattern.Abstracts.Gui;
using AbstractFactoryDesignPattern.Concrete.Button;
using AbstractFactoryDesignPattern.Concrete.CheckBox;

namespace AbstractFactoryDesignPattern.Concrete.Factory
{
    internal class LigthFactory : IGuiFactory
    {
        public IButton CreateButton() => new LightButton();

        public ICheckBox CreateCheckBox() => new LightCheckBox();
    }
}
