using UnityEngine;

namespace Match3.Demo
{
    public class SimpleTilePrefab : MonoBehaviour
    {
        [Header("Visual Settings")]
        public Color[] tileColors = {
            Color.red, Color.blue, Color.green, 
            Color.yellow, Color.magenta, Color.cyan
        };
        
        public void SetTileColor(int colorId)
        {
            var renderer = GetComponent<Renderer>();
            if (renderer != null && colorId < tileColors.Length)
            {
                renderer.material.color = tileColors[colorId];
            }
        }
        
        public void SetTileType(Match3.Core.TileType tileType)
        {
            // Có thể thêm visual effects cho các loại tile đặc biệt
            switch (tileType)
            {
                case Match3.Core.TileType.Striped:
                    transform.localScale = Vector3.one * 1.2f;
                    break;
                case Match3.Core.TileType.Rainbow:
                    transform.localScale = Vector3.one * 1.5f;
                    break;
                default:
                    transform.localScale = Vector3.one;
                    break;
            }
        }
    }
}
