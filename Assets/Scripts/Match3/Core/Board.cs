using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Match3.Core
{
    public class Board
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        private Tile[,] grid;
        
        public Board(int width, int height)
        {
            Width = width;
            Height = height;
            grid = new Tile[width, height];
        }
        
        public Tile GetTile(Vector2Int position)
        {
            if (IsValidPosition(position))
                return grid[position.x, position.y];
            return null;
        }
        
        public void SetTile(Vector2Int position, Tile tile)
        {
            if (IsValidPosition(position))
                grid[position.x, position.y] = tile;
        }
        
        public void Swap(Vector2Int a, Vector2Int b)
        {
            if (!IsValidPosition(a) || !IsValidPosition(b))
                return;
                
            Tile temp = grid[a.x, a.y];
            grid[a.x, a.y] = grid[b.x, b.y];
            grid[b.x, b.y] = temp;
        }
        
        public List<Match> FindMatches()
        {
            var matches = new List<Match>();
            var processed = new HashSet<Vector2Int>();
            
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (processed.Contains(pos))
                        continue;
                        
                    var tile = GetTile(pos);
                    if (tile == null)
                        continue;
                        
                    var match = FindMatchFromPosition(pos, tile.ColorId);
                    if (match != null && match.Positions.Count >= 3)
                    {
                        matches.Add(match);
                        foreach (var matchPos in match.Positions)
                            processed.Add(matchPos);
                    }
                }
            }
            
            return matches;
        }
        
        private Match FindMatchFromPosition(Vector2Int start, int colorId)
        {
            var positions = new List<Vector2Int>();
            var visited = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            
            queue.Enqueue(start);
            visited.Add(start);
            
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                positions.Add(current);
                
                var neighbors = GetNeighbors(current);
                foreach (var neighbor in neighbors)
                {
                    if (!visited.Contains(neighbor) && 
                        IsValidPosition(neighbor) && 
                        GetTile(neighbor)?.ColorId == colorId)
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }
            
            if (positions.Count >= 3)
            {
                var pattern = DeterminePattern(positions);
                return new Match(positions, colorId, pattern);
            }
            
            return null;
        }
        
        private List<Vector2Int> GetNeighbors(Vector2Int position)
        {
            return new List<Vector2Int>
            {
                position + Vector2Int.up,
                position + Vector2Int.down,
                position + Vector2Int.left,
                position + Vector2Int.right
            };
        }
        
        private MatchPattern DeterminePattern(List<Vector2Int> positions)
        {
            if (positions.Count == 3)
                return MatchPattern.Line;
            if (positions.Count == 4)
                return MatchPattern.Line;
            if (positions.Count >= 5)
                return MatchPattern.Line;
                
            return MatchPattern.Line;
        }
        
        public void ApplyActions(IEnumerable<MatchAction> actions)
        {
            foreach (var action in actions)
            {
                switch (action.Type)
                {
                    case MatchActionType.Remove:
                        foreach (var pos in action.TargetPositions)
                            SetTile(pos, null);
                        break;
                        
                    case MatchActionType.CreateSpecial:
                        foreach (var pos in action.TargetPositions)
                            SetTile(pos, action.NewTile?.Clone());
                        break;
                }
            }
        }
        
        public void PrintBoard()
        {
            Debug.Log("=== BOARD ===");
            for (int y = Height - 1; y >= 0; y--)
            {
                var row = "";
                for (int x = 0; x < Width; x++)
                {
                    var tile = GetTile(new Vector2Int(x, y));
                    row += tile != null ? $"{tile.ColorId:D2} " : ".. ";
                }
                Debug.Log($"Row {y}: {row}");
            }
            Debug.Log("============");
        }
        
        private bool IsValidPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < Width && 
                   position.y >= 0 && position.y < Height;
        }
    }
}

