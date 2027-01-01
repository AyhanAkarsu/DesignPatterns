// İşlem bir komut nesnesine dönüştürülür; çağıran nesne geri alma işlemini yönetir.
var lamp = new Lamp();
var remote = new Remote();
remote.Execute(new TurnOn(lamp));
if (!lamp.IsOn) throw new Exception("Açma başarısız");
remote.Execute(new TurnOn(lamp));
remote.Undo();
if (!lamp.IsOn) throw new Exception("Önceki durum korunmadı");
remote.Undo();
if (lamp.IsOn) throw new Exception("Geri alma başarısız");
Console.WriteLine("Command: OK");

interface ICommand { void Execute(); void Undo(); }
sealed class Lamp { public bool IsOn { get; set; } }
sealed class TurnOn(Lamp lamp) : ICommand
{
    private bool _old;
    public void Execute() { _old = lamp.IsOn; lamp.IsOn = true; }
    public void Undo() => lamp.IsOn = _old;
}
sealed class Remote
{
    private readonly Stack<ICommand> _history = new();
    public void Execute(ICommand command) { command.Execute(); _history.Push(command); }
    public void Undo() { if (_history.TryPop(out var command)) command.Undo(); }
}
