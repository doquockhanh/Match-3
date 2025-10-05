using System.Collections.Generic;
using UnityEngine;

namespace Match3.Core
{
    public class MatchAction
    {
        public MatchActionType Type { get; set; }
        public List<Vector2Int> TargetPositions { get; set; }
        public Tile NewTile { get; set; }
        
        public MatchAction(MatchActionType type, List<Vector2Int> targetPositions, Tile newTile = null)
        {
            Type = type;
            TargetPositions = new List<Vector2Int>(targetPositions);
            NewTile = newTile;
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

