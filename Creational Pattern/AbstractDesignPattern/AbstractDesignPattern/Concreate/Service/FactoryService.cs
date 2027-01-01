using AbstractFactoryDesignPattern.Abstracts.Factory;
using AbstractFactoryDesignPattern.Abstracts.Service;
using AbstractFactoryDesignPattern.Concrete.Factory;

namespace AbstractFactoryDesignPattern.Concrete.Service
{
    public class FactoryService : IFactoryService
    {
        public string SelectTheme(string themeName)
        {
            IGuiFactory guiFactory = themeName == "dark" ? new DarkFactory() : new LigthFactory();

            var button = guiFactory.CreateButton();
            var checkBox = guiFactory.CreateCheckBox();

            button.Render();
            checkBox.Check();

            return $"{themeName} theme implemented.";
        }
    }
}
