using System.Collections;
using System.Collections.Generic;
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
                
                // Xử lý gravity từ dưới lên trên
                for (int x = 0; x < board.Width; x++)
                {
                    for (int y = 1; y < board.Height; y++)
                    {
                        var currentPos = new Vector2Int(x, y);
                        var belowPos = new Vector2Int(x, y - 1);
                        
                        var currentTile = board.GetTile(currentPos);
                        var belowTile = board.GetTile(belowPos);
                        
                        // Nếu tile hiện tại có tile, tile bên dưới trống
                        if (currentTile != null && belowTile == null)
                        {
                            board.SetTile(belowPos, currentTile);
                            board.SetTile(currentPos, null);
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
                for (int y = 1; y < board.Height; y++)
                {
                    var currentPos = new Vector2Int(x, y);
                    var belowPos = new Vector2Int(x, y - 1);
                    
                    var currentTile = board.GetTile(currentPos);
                    var belowTile = board.GetTile(belowPos);
                    
                    if (currentTile != null && belowTile == null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
