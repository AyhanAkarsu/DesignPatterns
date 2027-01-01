// Bir yayıncı, durum değişikliğinde kayıtlı gözlemcileri bilgilendirir.
var sensor = new Sensor();
var display = new Display();
sensor.Changed += display.Update;
sensor.Set(24); sensor.Set(25);
sensor.Changed -= display.Update;
sensor.Set(30);
if (!display.Values.SequenceEqual(new[] { 24, 25 })) throw new Exception("Bildirim hatası");
Console.WriteLine("Observer: OK");

sealed class Sensor
{
    private int _temperature;
    public event Action<int>? Changed;
    public void Set(int temperature)
    {
        if (_temperature == temperature) return;
        _temperature = temperature;
        Changed?.Invoke(temperature);
    }
}
sealed class Display
{
    public List<int> Values { get; } = new();
    public void Update(int value) => Values.Add(value);
}
