namespace Match3.Core
{
    public class Tile
    {
        public int Id { get; set; }
        public int ColorId { get; set; }
        public TileType Type { get; set; }
        
        public Tile(int id, int colorId, TileType type = TileType.Attack)
        {
            Id = id;
            ColorId = colorId;
            Type = type;
        }
        
        public Tile Clone()
        {
            return new Tile(Id, ColorId, Type);
        }
        
        public override string ToString()
        {
            return $"Tile(Id:{Id}, Color:{ColorId}, Type:{Type})";
        }
    }
    
    public enum TileType
    {
        Attack,
        Defence,
        Heath,
        Mana,
        Crit,
        Exp
    }
}

