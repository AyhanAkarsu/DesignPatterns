using FlyweightDesignPattern.Abstraction;
using FlyweightDesignPattern.Concreate;

namespace FlyweightDesignPattern.Factory
{
    public class TileFactory
    {
        private readonly Dictionary<string, ITile> _tileCathe = new();

        public ITile GetTile(string type)
        {
            if(_tileCathe.TryGetValue(type, out var tile)) 
                return tile;

            tile = type switch
            {
                "grass" => new GrassTile(),
                "water" => new WaterTile(),
                _ => throw new Exception("Unknown tile type")
            };

            _tileCathe[type] = tile;

            return tile;
        }
    }
}
