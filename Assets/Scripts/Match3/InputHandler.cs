using UnityEngine;
using Match3.Core;

namespace Match3
{
    public class InputHandler : MonoBehaviour
    {
        private Board board;
        private BoardController boardController;
        private System.Action<Vector2Int, Vector2Int> onTileSwap;
        
        private Vector2Int? selectedPosition = null;
        private bool isInputEnabled = true;
        
        public void Initialize(Board board, System.Action<Vector2Int, Vector2Int> onTileSwap)
        {
            this.board = board;
            this.onTileSwap = onTileSwap;
            boardController = FindFirstObjectByType<BoardController>();
        }
        
        void Update()
        {
            if (!isInputEnabled) return;
            
            HandleInput();
        }
        
        void HandleInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                HandleMouseClick();
            }
        }
        
        void HandleMouseClick()
        {
            if (boardController == null) return;
            
            // Tính toán vị trí trên board từ vị trí chuột (không phụ thuộc tên object hay collider)
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            Vector2Int boardPos = boardController.GetBoardPosition(mouseWorld);
            
            if (!boardController.IsValidBoardPosition(boardPos))
                return;
                
            if (selectedPosition == null)
            {
                // Chọn tile đầu tiên
                selectedPosition = boardPos;
                HighlightTile(boardPos, true);
            }
            else
            {
                // Chọn tile thứ hai
                if (selectedPosition == boardPos)
                {
                    // Bỏ chọn
                    HighlightTile(boardPos, false);
                    selectedPosition = null;
                }
                else if (IsAdjacent(selectedPosition.Value, boardPos))
                {
                    // Thực hiện swap
                    onTileSwap?.Invoke(selectedPosition.Value, boardPos);
                    HighlightTile(selectedPosition.Value, false);
                    selectedPosition = null;
                }
                else
                {
                    // Chọn tile mới
                    HighlightTile(selectedPosition.Value, false);
                    selectedPosition = boardPos;
                    HighlightTile(boardPos, true);
                }
            }
        }
        
        bool IsAdjacent(Vector2Int pos1, Vector2Int pos2)
        {
            Vector2Int diff = pos1 - pos2;
            return (diff.x == 0 && Mathf.Abs(diff.y) == 1) || 
                   (diff.y == 0 && Mathf.Abs(diff.x) == 1);
        }
        
        void HighlightTile(Vector2Int position, bool highlight)
        {
            // Lấy tile object trực tiếp từ BoardController để tránh phụ thuộc vào tên object
            var tileObjects = boardController.GetTileObjects();
            if (!tileObjects.ContainsKey(position)) return;
            var tileObj = tileObjects[position];
            if (tileObj == null) return;
            
            // Dùng scale để highlight (an toàn với nhiều prefab khác nhau)
            float baseScale = boardController != null ? boardController.tileSize : 1f;
            tileObj.transform.localScale = highlight ? Vector3.one * baseScale * 1.1f : Vector3.one * baseScale;
        }
        
        
        public void SetInputEnabled(bool enabled)
        {
            isInputEnabled = enabled;
        }
    }
}
