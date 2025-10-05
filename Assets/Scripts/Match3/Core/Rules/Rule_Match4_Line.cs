using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Match3.Core.Rules
{
    public class Rule_Match4_Line : IMatchRule
    {
        public MatchAction Evaluate(Match match)
        {
            if (match.Positions.Count == 4 && IsLinePattern(match.Positions))
            {
                var centerPos = GetCenterPosition(match.Positions);
                var stripedTile = new Tile(0, match.ColorId, TileType.Striped);
                
                return new MatchAction(MatchActionType.CreateSpecial, 
                    new List<Vector2Int> { centerPos }, stripedTile);
            }
            
            return null;
        }
        
        private bool IsLinePattern(List<Vector2Int> positions)
        {
            if (positions.Count != 4) return false;
            
            // Kiểm tra xem có phải đường thẳng không
            var sortedX = positions.OrderBy(p => p.x).ToList();
            var sortedY = positions.OrderBy(p => p.y).ToList();
            
            // Kiểm tra hàng ngang
            bool isHorizontal = sortedX.All(p => p.y == sortedX[0].y) && 
                               sortedX[3].x - sortedX[0].x == 3;
            
            // Kiểm tra hàng dọc  
            bool isVertical = sortedY.All(p => p.x == sortedY[0].x) && 
                             sortedY[3].y - sortedY[0].y == 3;
            
            return isHorizontal || isVertical;
        }
        
        private Vector2Int GetCenterPosition(List<Vector2Int> positions)
        {
            int sumX = 0, sumY = 0;
            foreach (var pos in positions)
            {
                sumX += pos.x;
                sumY += pos.y;
            }
            return new Vector2Int(sumX / positions.Count, sumY / positions.Count);
        }
    }
}

