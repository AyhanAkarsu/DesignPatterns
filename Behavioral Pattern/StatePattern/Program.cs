// Nesnenin davranışı mevcut durum nesnesi ile belirlenir.
var door = new Door();
if (door.Status != "Kapalı") throw new Exception("Başlangıç hatası");
door.Toggle();
if (door.Status != "Açık") throw new Exception("Açılma hatası");
door.Toggle();
if (door.Status != "Kapalı") throw new Exception("Kapanma hatası");
Console.WriteLine("State: OK");

interface IDoorState { string Name { get; } IDoorState Toggle(); }
sealed class Closed : IDoorState
{
    public string Name => "Kapalı";
    public IDoorState Toggle() => new Open();
}
sealed class Open : IDoorState
{
    public string Name => "Açık";
    public IDoorState Toggle() => new Closed();
}
sealed class Door
{
    private IDoorState _state = new Closed();
    public string Status => _state.Name;
    public void Toggle() => _state = _state.Toggle();
}
