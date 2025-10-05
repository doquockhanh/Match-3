using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Match3.Core;

namespace Match3
{
    public class BoardController : MonoBehaviour
    {
        [Header("UI References")]
        public Transform tileContainer;
        public GameObject tilePrefab;
        public float tileSize = 1f;
        public float spacing = 0.1f;
        
        private Board board;
        private Dictionary<Vector2Int, GameObject> tileObjects;
        private Dictionary<int, Color> colorMap;
        
        public void Initialize(Board board)
        {
            this.board = board;
            tileObjects = new Dictionary<Vector2Int, GameObject>();
            CreateColorMap();
            CreateTileObjects();
        }
        
        void CreateColorMap()
        {
            colorMap = new Dictionary<int, Color>
            {
                {0, Color.red},
                {1, Color.blue},
                {2, Color.green},
                {3, Color.yellow},
                {4, Color.magenta},
                {5, Color.cyan}
            };
        }
        
        void CreateTileObjects()
        {
            // Xóa tiles cũ
            foreach (var kvp in tileObjects)
            {
                if (kvp.Value != null)
                    DestroyImmediate(kvp.Value);
            }
            tileObjects.Clear();
            
            // Tạo tiles mới
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    CreateTileObject(pos);
                }
            }
        }
        
        void CreateTileObject(Vector2Int position)
        {
            if (tilePrefab == null) return;
            
            var tileObj = Instantiate(tilePrefab, tileContainer);
            tileObj.name = $"Tile_{position.x}_{position.y}";
            
            // Đặt vị trí
            var worldPos = GetWorldPosition(position);
            tileObj.transform.position = worldPos;
            
            // Lưu reference
            tileObjects[position] = tileObj;
            
            // Đảm bảo tile được active
            tileObj.SetActive(true);
            
            UpdateTileVisual(position);
        }
        
        Vector3 GetWorldPosition(Vector2Int boardPos)
        {
            float tileSpacing = tileSize + spacing;
            float x = boardPos.x * tileSpacing;
            float y = boardPos.y * tileSpacing;
            
            // Nếu tileContainer có offset, cộng thêm
            Vector3 containerPos = tileContainer.position;
            return new Vector3(x + containerPos.x, y + containerPos.y, containerPos.z);
        }
        
        public void UpdateVisuals()
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    UpdateTileVisual(pos);
                }
            }
        }
        
        void UpdateTileVisual(Vector2Int position)
        {
            if (!tileObjects.ContainsKey(position))
                return;
                
            var tileObj = tileObjects[position];
            var tile = board.GetTile(position);
            
            if (tile == null)
            {
                // Nếu tile null, hiển thị tile mặc định (màu xám)
                tileObj.SetActive(true);
                var spriteRenderer = tileObj.GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = Color.gray;
                }
                tileObj.transform.localScale = Vector3.one * tileSize;
                return;
            }
            
            tileObj.SetActive(true);
            
            // Cập nhật màu sắc cho 2D
            var spriteRenderer2 = tileObj.GetComponent<SpriteRenderer>();
            if (spriteRenderer2 != null)
            {
                if (colorMap.ContainsKey(tile.ColorId))
                {
                    spriteRenderer2.color = colorMap[tile.ColorId];
                }
                else
                {
                    // Fallback color
                    spriteRenderer2.color = GetFallbackColor(tile.ColorId);
                }
            }
            
            // Cập nhật kích thước
            tileObj.transform.localScale = Vector3.one * tileSize;
        }
        
        Color GetFallbackColor(int colorId)
        {
            Color[] fallbackColors = { 
                Color.red, Color.blue, Color.green, 
                Color.yellow, Color.magenta, Color.cyan,
                Color.white, Color.gray, Color.black
            };
            return fallbackColors[colorId % fallbackColors.Length];
        }
        
        public Vector2Int GetBoardPosition(Vector3 worldPosition)
        {
            // Tính toán ngược lại từ GetWorldPosition
            float tileSpacing = tileSize + spacing;
            Vector3 containerPos = tileContainer.position;
            
            // Trừ đi offset của container
            float relativeX = worldPosition.x - containerPos.x;
            float relativeY = worldPosition.y - containerPos.y;
            
            int x = Mathf.RoundToInt(relativeX / tileSpacing);
            int y = Mathf.RoundToInt(relativeY / tileSpacing);
            
            return new Vector2Int(x, y);
        }
        
        public bool IsValidBoardPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < board.Width && 
                   position.y >= 0 && position.y < board.Height;
        }
    }
}
