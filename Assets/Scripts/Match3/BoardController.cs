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
            var tileObj = Instantiate(tilePrefab, tileContainer);
            tileObj.name = $"Tile_{position.x}_{position.y}";
            
            // Đặt vị trí
            var worldPos = GetWorldPosition(position);
            tileObj.transform.position = worldPos;
            
            // Lưu reference
            tileObjects[position] = tileObj;
            
            UpdateTileVisual(position);
        }
        
        Vector3 GetWorldPosition(Vector2Int boardPos)
        {
            float x = boardPos.x * (tileSize + spacing);
            float y = boardPos.y * (tileSize + spacing);
            return new Vector3(x, y, 0);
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
                tileObj.SetActive(false);
                return;
            }
            
            tileObj.SetActive(true);
            
            // Cập nhật màu sắc
            var renderer = tileObj.GetComponent<Renderer>();
            if (renderer != null && colorMap.ContainsKey(tile.ColorId))
            {
                renderer.material.color = colorMap[tile.ColorId];
            }
            
            // Cập nhật kích thước
            tileObj.transform.localScale = Vector3.one * tileSize;
        }
        
        public Vector2Int GetBoardPosition(Vector3 worldPosition)
        {
            var localPos = tileContainer.InverseTransformPoint(worldPosition);
            int x = Mathf.RoundToInt(localPos.x / (tileSize + spacing));
            int y = Mathf.RoundToInt(localPos.y / (tileSize + spacing));
            return new Vector2Int(x, y);
        }
        
        public bool IsValidBoardPosition(Vector2Int position)
        {
            return position.x >= 0 && position.x < board.Width && 
                   position.y >= 0 && position.y < board.Height;
        }
    }
}
