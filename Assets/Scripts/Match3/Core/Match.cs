using System.Collections.Generic;
using UnityEngine;

namespace Match3.Core
{
    public class Match
    {
        public List<Vector2Int> Positions { get; set; }
        public int ColorId { get; set; }
        public MatchPattern Pattern { get; set; }
        
        public Match(List<Vector2Int> positions, int colorId, MatchPattern pattern)
        {
            Positions = new List<Vector2Int>(positions);
            ColorId = colorId;
            Pattern = pattern;
        }
        
        public override string ToString()
        {
            return $"Match(Color:{ColorId}, Pattern:{Pattern}, Count:{Positions.Count})";
        }
    }
    
    public enum MatchPattern
    {
        Line,
        LShape,
        TShape,
        Cross,
        Square
    }
}

