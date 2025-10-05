using System.Collections;
using UnityEngine;
using Match3.Core;

namespace Match3
{
    public class GravityHandler : MonoBehaviour
    {
        private Board board;
        private TileSpawner tileSpawner;
        
        public void Initialize(Board board)
        {
            this.board = board;
            tileSpawner = GetComponent<TileSpawner>();
        }
        
        public IEnumerator ProcessGravity()
        {
            bool hasMoved = true;
            int maxIterations = board.Height;
            int iterations = 0;
            
            while (hasMoved && iterations < maxIterations)
            {
                hasMoved = false;
                iterations++;
                
                // Xử lý gravity từ dưới lên trên (tiles rơi xuống)
                for (int x = 0; x < board.Width; x++)
                {
                    for (int y = 0; y < board.Height - 1; y++) // Từ dưới lên
                    {
                        var currentPos = new Vector2Int(x, y);
                        var abovePos = new Vector2Int(x, y + 1);
                        
                        var currentTile = board.GetTile(currentPos);
                        var aboveTile = board.GetTile(abovePos);
                        
                        // Nếu vị trí hiện tại trống, tile phía trên rơi xuống
                        if (currentTile == null && aboveTile != null)
                        {
                            board.SetTile(currentPos, aboveTile);
                            board.SetTile(abovePos, null);
                            hasMoved = true;
                        }
                    }
                }
                
                if (hasMoved)
                {
                    yield return new WaitForSeconds(0.1f);
                }
            }
            
            // Fill empty positions
            tileSpawner.FillEmptyPositions();
        }
        
        public bool HasGravityToProcess()
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height - 1; y++)
                {
                    var currentPos = new Vector2Int(x, y);
                    var abovePos = new Vector2Int(x, y + 1);
                    
                    var currentTile = board.GetTile(currentPos);
                    var aboveTile = board.GetTile(abovePos);
                    
                    if (currentTile == null && aboveTile != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
