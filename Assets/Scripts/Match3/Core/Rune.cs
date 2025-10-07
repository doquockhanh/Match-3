namespace Match3.Core
{
    public class Rune
    {
        public int Id { get; set; }
        public int ColorId { get; set; }
        public RuneType Type { get; set; }
        
        public Rune(int id, int colorId, RuneType type = RuneType.Attack)
        {
            Id = id;
            ColorId = colorId;
            Type = type;
        }
        
        public Rune Clone()
        {
            return new Rune(Id, ColorId, Type);
        }
        
        public override string ToString()
        {
            return $"Rune(Id:{Id}, Color:{ColorId}, Type:{Type})";
        }
    }
    
    public enum RuneType
    {
        Attack,
        Defence,
        Heath,
        Mana,
        Gold,
        Exp
    }
}

