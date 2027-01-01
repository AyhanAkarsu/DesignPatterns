using FlyweightDesignPattern.Abstraction;

namespace FlyweightDesignPattern.Concreate
{
    public class WaterTile : ITile
    {
        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawing Water at ({x},{y})");
        }
    }
}
