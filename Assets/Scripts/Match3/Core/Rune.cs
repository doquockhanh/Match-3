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
        Attack = 0,    // ColorId 0
        Crit = 1,      // ColorId 1  
        Heal = 2,      // ColorId 2
        Defence = 3,   // ColorId 3
        Mana = 4,      // ColorId 4
        Exp = 5        // ColorId 5
    }
}

