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
            
            // Sử dụng raycast với BoxCollider thay vì tính toán position
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
            
            if (hit.collider == null) return;
            
            // Lấy position từ tile object name
            string tileName = hit.collider.gameObject.name;
            if (!tileName.StartsWith("Tile_")) return;
            
            string[] parts = tileName.Split('_');
            if (parts.Length != 3) return;
            
            int x = int.Parse(parts[1]);
            int y = int.Parse(parts[2]);
            Vector2Int boardPos = new Vector2Int(x, y);
            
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
            // Tìm tile object và thay đổi màu sắc
            var tileObj = GameObject.Find($"Tile_{position.x}_{position.y}");
            if (tileObj != null)
            {
                var spriteRenderer = tileObj.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    if (highlight)
                    {
                        spriteRenderer.color = Color.white;
                    }
                    else
                    {
                        // Khôi phục màu gốc
                        var tile = board.GetTile(position);
                        if (tile != null)
                        {
                            spriteRenderer.color = GetTileColor(tile.ColorId);
                        }
                    }
                }
            }
        }
        
        Color GetTileColor(int colorId)
        {
            // Simple color mapping
            Color[] colors = { Color.red, Color.blue, Color.green, Color.yellow, Color.magenta, Color.cyan };
            return colors[colorId % colors.Length];
        }
        
        public void SetInputEnabled(bool enabled)
        {
            isInputEnabled = enabled;
        }
    }
}
