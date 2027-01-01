// Yeni işlemler, ziyaret edilen sınıfları değiştirmeden ziyaretçi üzerinden tanımlanır.
IShape[] shapes = { new Rectangle(3, 4), new Circle(2) };
var visitor = new AreaVisitor();
double total = shapes.Sum(shape => shape.Accept(visitor));
if (Math.Abs(total - (12 + 4 * Math.PI)) > 1e-9) throw new Exception("Alan hesabı hatası");
Console.WriteLine("Visitor: OK");

interface IShape { double Accept(IShapeVisitor visitor); }
interface IShapeVisitor { double Visit(Rectangle rectangle); double Visit(Circle circle); }
sealed record Rectangle(double Width, double Height) : IShape
{
    public double Accept(IShapeVisitor visitor) => visitor.Visit(this);
}
sealed record Circle(double Radius) : IShape
{
    public double Accept(IShapeVisitor visitor) => visitor.Visit(this);
}
sealed class AreaVisitor : IShapeVisitor
{
    public double Visit(Rectangle rectangle) => rectangle.Width * rectangle.Height;
    public double Visit(Circle circle) => Math.PI * circle.Radius * circle.Radius;
}
