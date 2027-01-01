using FlyweightDesignPattern.Abstraction;

namespace FlyweightDesignPattern.Concreate
{
    public class GrassTile : ITile
    {
        public void Draw(int x, int y)
        {
            Console.WriteLine($"Drawing Grass at ({x},{y})");
        }
    }
}
