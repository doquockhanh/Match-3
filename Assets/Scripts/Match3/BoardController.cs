using System.Collections.Generic;
using UnityEngine;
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
        
        public Dictionary<Vector2Int, GameObject> GetTileObjects()
        {
            return tileObjects;
        }
        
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
            
            // Đặt vị trí - sử dụng local position trong tileContainer
            var localPos = GetLocalPosition(position);
            tileObj.transform.localPosition = localPos;
            
            // Lưu reference
            tileObjects[position] = tileObj;
            
            // Đảm bảo tile được active
            tileObj.SetActive(true);
            
            UpdateTileVisual(position);
        }
        
        public Vector3 GetLocalPosition(Vector2Int boardPos)
        {
            float tileSpacing = tileSize + spacing;
            float x = boardPos.x * tileSpacing;
            float y = boardPos.y * tileSpacing;
            
            return new Vector3(x, y, 0);
        }
        
        public Vector3 GetWorldPosition(Vector2Int boardPos)
        {
            // Sử dụng local position và chuyển sang world position
            Vector3 localPos = GetLocalPosition(boardPos);
            return tileContainer.TransformPoint(localPos);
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
            
            // Cập nhật position của tile
            tileObj.transform.localPosition = GetLocalPosition(position);
            
            if (tile == null)
            {
                // Nếu tile null, ẩn tile
                tileObj.SetActive(false);
                return;
            }
            
            tileObj.SetActive(true);
            
            // Cập nhật màu sắc cho 2D
            var spriteRenderer = tileObj.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                if (colorMap.ContainsKey(tile.ColorId))
                {
                    spriteRenderer.color = colorMap[tile.ColorId];
                }
                else
                {
                    // Fallback color
                    spriteRenderer.color = GetFallbackColor(tile.ColorId);
                }
            }
            
            // Cập nhật kích thước và hiệu ứng cho special tiles
            switch (tile.Type)
            {
                case TileType.Striped:
                    tileObj.transform.localScale = Vector3.one * tileSize * 1.2f;
                    break;
                case TileType.Rainbow:
                    tileObj.transform.localScale = Vector3.one * tileSize * 1.5f;
                    break;
                case TileType.Bomb:
                    tileObj.transform.localScale = Vector3.one * tileSize * 1.3f;
                    break;
                default:
                    tileObj.transform.localScale = Vector3.one * tileSize;
                    break;
            }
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
            // Chuyển từ world position sang local position trong tileContainer
            Vector3 localPos = tileContainer.InverseTransformPoint(worldPosition);
            
            // Tính toán ngược lại từ GetWorldPosition
            float tileSpacing = tileSize + spacing;
            
            int x = Mathf.RoundToInt(localPos.x / tileSpacing);
            int y = Mathf.RoundToInt(localPos.y / tileSpacing);
            
            // Đảm bảo trong phạm vi board
            x = Mathf.Clamp(x, 0, board.Width - 1);
            y = Mathf.Clamp(y, 0, board.Height - 1);
            
            return new Vector2Int(x, y);
        }
        
        public bool IsValidBoardPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < board.Width && 
                   position.y >= 0 && position.y < board.Height;
        }
    }
}
