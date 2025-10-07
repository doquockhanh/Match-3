using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;

namespace Match3
{
    [System.Serializable]
    public class FallData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
        public List<Vector3> targetPositions = new List<Vector3>();
    }
    
    [System.Serializable]
    public class SpawnData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
    }
    
    public class GravityHandler : MonoBehaviour
    {
        private Board board;
        private TileSpawner tileSpawner;
        private FallData lastFallData;
        private SpawnData lastSpawnData;
        public BoardController boardController;
        
        public void Initialize(Board board)
        {
            this.board = board;
            tileSpawner = GetComponent<TileSpawner>();

            if(boardController == null)
            {
                boardController = GetComponent<BoardController>();
            }
        }
        
        public IEnumerator ProcessGravity()
        {
            lastFallData = new FallData();
            lastSpawnData = new SpawnData();
            
            // Bước 1: Xử lý gravity cho tiles hiện có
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
                            
                            // Track fall data for animation
                            lastFallData.positions.Add(abovePos);
                            lastFallData.targetPositions.Add(GetLocalPosition(currentPos));
                        }
                    }
                }
                
                if (hasMoved)
                {
                    yield return new WaitForSeconds(0.1f);
                }
            }
            
            // Bước 2: Track vị trí trống để tạo tiles mới (sẽ được tạo trong animation)
            var emptyPositions = GetEmptyPositions();
            foreach (var pos in emptyPositions)
            {
                lastSpawnData.positions.Add(pos);
            }
        }
        
        Vector3 GetLocalPosition(Vector2Int boardPos)
        {
            // Sử dụng BoardController để tính toán vị trí chính xác
            if (boardController != null)
            {
                return boardController.GetWorldPosition(boardPos);
            }
            else
            {
                // Fallback calculation - sử dụng cùng logic với BoardController
                float tileSpacing = 1.1f; // tileSize + spacing
                float x = boardPos.x * tileSpacing;
                float y = boardPos.y * tileSpacing;
                return new Vector3(x, y, 0);
            }
        }
        
        List<Vector2Int> GetEmptyPositions()
        {
            var emptyPositions = new List<Vector2Int>();
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (board.GetTile(pos) == null)
                    {
                        emptyPositions.Add(pos);
                    }
                }
            }
            return emptyPositions;
        }
        
        public FallData GetLastFallData()
        {
            return lastFallData;
        }
        
        public SpawnData GetLastSpawnData()
        {
            return lastSpawnData;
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
