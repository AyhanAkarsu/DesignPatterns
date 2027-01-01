// Proxy, pahalı bir nesneye erişimi denetler ve gerektiğinde oluşturur.
var proxy = new ImageProxy("örnek.png");
if (proxy.LoadCount != 0) throw new Exception("Erken yükleme");
if (proxy.Display() != "örnek.png" || proxy.Display() != "örnek.png" || proxy.LoadCount != 1)
    throw new Exception("Önbellek hatası");
Console.WriteLine("Proxy: OK");

interface IImage { string Display(); }
sealed class RealImage(string fileName) : IImage
{
    public string Display() => fileName;
}
sealed class ImageProxy(string fileName) : IImage
{
    private RealImage? _image;
    public int LoadCount { get; private set; }
    public string Display()
    {
        if (_image is null) { _image = new RealImage(fileName); LoadCount++; }
        return _image.Display();
    }
}
