using AbstractFactoryDesignPattern.Abstracts.Gui;

namespace AbstractFactoryDesignPattern.Abstracts.Factory
{
    public interface IGuiFactory
    {
        IButton CreateButton();
        ICheckBox CreateCheckBox();
    }
}
