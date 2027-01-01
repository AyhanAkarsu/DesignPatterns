// Aynı tür karo nesnelerini paylaşarak nesne sayısını azaltır.

using FlyweightDesignPattern.Abstraction;
using FlyweightDesignPattern.Factory;

TileFactory tileFactory = new TileFactory();

ITile[,] map = new ITile[3,3]
{
    { tileFactory.GetTile("grass"), tileFactory.GetTile("water"), tileFactory.GetTile("grass") },
    { tileFactory.GetTile("water"), tileFactory.GetTile("water"), tileFactory.GetTile("grass") },
    { tileFactory.GetTile("grass"), tileFactory.GetTile("grass"), tileFactory.GetTile("water") } 
};

for(int i = 0;  i < 3; i++)
{
    for(int j = 0; j < 3; j++)
    {
        map[i ,j].Draw(i,j);
    }
}
if (!ReferenceEquals(tileFactory.GetTile("grass"), tileFactory.GetTile("grass")) || ReferenceEquals(tileFactory.GetTile("grass"), tileFactory.GetTile("water")))
    throw new Exception("Flyweight paylaşımı hatalı.");
Console.WriteLine("Flyweight: OK");
