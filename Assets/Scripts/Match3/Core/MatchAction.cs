using System.Collections.Generic;
using UnityEngine;

namespace Match3.Core
{
    public class MatchAction
    {
        public MatchActionType Type { get; set; }
        public List<Vector2Int> TargetPositions { get; set; }
        public Rune NewRune { get; set; }
        
        public MatchAction(MatchActionType type, List<Vector2Int> targetPositions, Rune newRune = null)
        {
            Type = type;
            TargetPositions = new List<Vector2Int>(targetPositions);
            NewRune = newRune;
        }
        
        public override string ToString()
        {
            return $"MatchAction(Type:{Type}, Positions:{TargetPositions.Count})";
        }
    }
    
    public enum MatchActionType
    {
        Remove,
        CreateSpecial
    }
}

