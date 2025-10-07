using UnityEngine;
using Match3.Core;

namespace Match3
{
    public class InputHandler : MonoBehaviour
    {
        private Board board;
        private BoardController boardController;
        private System.Action<Vector2Int, Vector2Int> onRuneSwap;
        
        private Vector2Int? selectedPosition = null;
        private bool isInputEnabled = true;
        
        public void Initialize(Board board, System.Action<Vector2Int, Vector2Int> onRuneSwap)
        {
            this.board = board;
            this.onRuneSwap = onRuneSwap;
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
                // Chọn Rune đầu tiên
                selectedPosition = boardPos;
                HighlightRune(boardPos, true);
            }
            else
            {
                // Chọn Rune thứ hai
                if (selectedPosition == boardPos)
                {
                    // Bỏ chọn
                    HighlightRune(boardPos, false);
                    selectedPosition = null;
                }
                else if (IsAdjacent(selectedPosition.Value, boardPos))
                {
                    // Thực hiện swap
                    onRuneSwap?.Invoke(selectedPosition.Value, boardPos);
                    HighlightRune(selectedPosition.Value, false);
                    selectedPosition = null;
                }
                else
                {
                    // Chọn Rune mới
                    HighlightRune(selectedPosition.Value, false);
                    selectedPosition = boardPos;
                    HighlightRune(boardPos, true);
                }
            }
        }
        
        bool IsAdjacent(Vector2Int pos1, Vector2Int pos2)
        {
            Vector2Int diff = pos1 - pos2;
            return (diff.x == 0 && Mathf.Abs(diff.y) == 1) || 
                   (diff.y == 0 && Mathf.Abs(diff.x) == 1);
        }
        
        void HighlightRune(Vector2Int position, bool highlight)
        {
            // Lấy Rune object trực tiếp từ BoardController để tránh phụ thuộc vào tên object
            var RuneObjects = boardController.GetRuneObjects();
            if (!RuneObjects.ContainsKey(position)) return;
            var RuneObj = RuneObjects[position];
            if (RuneObj == null) return;
            
            // Dùng scale để highlight (an toàn với nhiều prefab khác nhau)
            float baseScale = boardController != null ? boardController.RuneSize : 1f;
            RuneObj.transform.localScale = highlight ? Vector3.one * baseScale * 1.1f : Vector3.one * baseScale;
        }
        
        
        public void SetInputEnabled(bool enabled)
        {
            isInputEnabled = enabled;
        }
    }
}
