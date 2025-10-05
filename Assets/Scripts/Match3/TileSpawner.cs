using UnityEngine;
using Match3.Core;

namespace Match3
{
    public class TileSpawner : MonoBehaviour
    {
        private Board board;
        private int colorCount;
        private System.Random random;
        
        public void Initialize(Board board, int colorCount)
        {
            this.board = board;
            this.colorCount = colorCount;
            random = new System.Random();
        }
        
        public Tile CreateRandomTile(Vector2Int position)
        {
            int colorId = random.Next(0, colorCount);
            int tileId = position.x * board.Height + position.y; // Unique ID
            return new Tile(tileId, colorId, TileType.Normal);
        }
        
        public Tile CreateTile(int colorId, TileType type = TileType.Normal)
        {
            int tileId = random.Next(1000, 9999); // Random unique ID
            return new Tile(tileId, colorId, type);
        }
        
        public void FillEmptyPositions()
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (board.GetTile(pos) == null)
                    {
                        var tile = CreateRandomTile(pos);
                        board.SetTile(pos, tile);
                    }
                }
            }
        }
    }
}
