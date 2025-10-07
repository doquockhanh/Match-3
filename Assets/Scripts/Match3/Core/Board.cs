using System.Collections.Generic;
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
            
            // Tìm horizontal matches
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width - 2; x++)
                {
                    var pos = new Vector2Int(x, y);
                    if (processed.Contains(pos))
                        continue;
                        
                    var match = FindHorizontalMatchFromPosition(pos);
                    if (match != null && match.Positions.Count >= 3)
                    {
                        matches.Add(match);
                        foreach (var matchPos in match.Positions)
                            processed.Add(matchPos);
                    }
                }
            }
            
            // Tìm vertical matches
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height - 2; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (processed.Contains(pos))
                        continue;
                        
                    var match = FindVerticalMatchFromPosition(pos);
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
        
        private Match FindHorizontalMatchFromPosition(Vector2Int start)
        {
            var tile = GetTile(start);
            if (tile == null) return null;
            
            var positions = new List<Vector2Int>();
            int colorId = tile.ColorId;
            
            // Tìm về bên trái
            for (int x = start.x; x >= 0; x--)
            {
                var pos = new Vector2Int(x, start.y);
                var currentTile = GetTile(pos);
                if (currentTile != null && currentTile.ColorId == colorId)
                {
                    positions.Insert(0, pos);
                }
                else
                {
                    break;
                }
            }
            
            // Tìm về bên phải (bỏ qua vị trí start vì đã thêm rồi)
            for (int x = start.x + 1; x < Width; x++)
            {
                var pos = new Vector2Int(x, start.y);
                var currentTile = GetTile(pos);
                if (currentTile != null && currentTile.ColorId == colorId)
                {
                    positions.Add(pos);
                }
                else
                {
                    break;
                }
            }
            
            if (positions.Count >= 3)
            {
                return new Match(positions, colorId, DeterminePattern(positions));
            }
            
            return null;
        }
        
        private Match FindVerticalMatchFromPosition(Vector2Int start)
        {
            var tile = GetTile(start);
            if (tile == null) return null;
            
            var positions = new List<Vector2Int>();
            int colorId = tile.ColorId;
            
            // Tìm xuống dưới
            for (int y = start.y; y >= 0; y--)
            {
                var pos = new Vector2Int(start.x, y);
                var currentTile = GetTile(pos);
                if (currentTile != null && currentTile.ColorId == colorId)
                {
                    positions.Insert(0, pos);
                }
                else
                {
                    break;
                }
            }
            
            // Tìm lên trên (bỏ qua vị trí start vì đã thêm rồi)
            for (int y = start.y + 1; y < Height; y++)
            {
                var pos = new Vector2Int(start.x, y);
                var currentTile = GetTile(pos);
                if (currentTile != null && currentTile.ColorId == colorId)
                {
                    positions.Add(pos);
                }
                else
                {
                    break;
                }
            }
            
            if (positions.Count >= 3)
            {
                return new Match(positions, colorId, DeterminePattern(positions));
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
            if (positions.Count < 3) return MatchPattern.Line;
            
            // Kiểm tra xem có phải đường thẳng không
            bool isHorizontal = true;
            bool isVertical = true;
            
            int firstX = positions[0].x;
            int firstY = positions[0].y;
            
            foreach (var pos in positions)
            {
                if (pos.x != firstX) isVertical = false;
                if (pos.y != firstY) isHorizontal = false;
            }
            
            if (isHorizontal || isVertical)
            {
                if (positions.Count == 3) return MatchPattern.Line;
                if (positions.Count == 4) return MatchPattern.Line;
                if (positions.Count >= 5) return MatchPattern.Line;
            }
            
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

