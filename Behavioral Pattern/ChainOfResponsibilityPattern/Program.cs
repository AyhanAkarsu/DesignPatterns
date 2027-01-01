// İstek, onu işleyebilecek ilk işleyiciye zincir boyunca aktarılır.
var chain = new BasicSupport();
chain.SetNext(new AdvancedSupport());
if (chain.Handle(1) != "Temel" || chain.Handle(2) != "Uzman" || chain.Handle(3) != "Çözülemedi")
    throw new Exception("Zincir hatası");
Console.WriteLine("Chain of Responsibility: OK");

abstract class SupportHandler
{
    private SupportHandler? _next;
    public void SetNext(SupportHandler next) => _next = next;
    public string Handle(int level) => CanHandle(level) ? Resolve() : _next?.Handle(level) ?? "Çözülemedi";
    protected abstract bool CanHandle(int level);
    protected abstract string Resolve();
}
sealed class BasicSupport : SupportHandler
{
    protected override bool CanHandle(int level) => level == 1;
    protected override string Resolve() => "Temel";
}
sealed class AdvancedSupport : SupportHandler
{
    protected override bool CanHandle(int level) => level == 2;
    protected override string Resolve() => "Uzman";
}
