using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using Match3.Core;
using DG.Tweening;

namespace Match3
{
    public class BoardController : MonoBehaviour
    {
        [Header("UI References")]
        public Transform tileContainer;
        // Legacy single prefab is replaced by per-type prefabs
        [Header("Tile Prefabs by Type (ColorId → Type)")]
        public GameObject attackTilePrefab; // ColorId 0
        public GameObject critTilePrefab;   // ColorId 1
        public GameObject healTilePrefab;   // ColorId 2
        public GameObject sealTilePrefab;   // ColorId 3
        public GameObject manaTilePrefab;   // ColorId 4
        public GameObject expTilePrefab;    // ColorId 5
        public float tileSize = 1f;
        public float spacing = 0.1f;
        
        private Board board;
        private Dictionary<Vector2Int, GameObject> tileObjects;
        // Track which visual key is currently instantiated at a position to allow swapping prefabs when type changes
        private Dictionary<Vector2Int, string> currentVisualKeyByPos;
        
        public Dictionary<Vector2Int, GameObject> GetTileObjects()
        {
            return tileObjects;
        }
        
        public void Initialize(Board board)
        {
            this.board = board;
            tileObjects = new Dictionary<Vector2Int, GameObject>();
            currentVisualKeyByPos = new Dictionary<Vector2Int, string>();
            CreateTileObjects();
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
            currentVisualKeyByPos.Clear();
            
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
            // Instantiate based on the tile type at this position
            var tile = board.GetTile(position);

            var prefab = GetPrefabForTile(tile);
            var tileObj = prefab != null ? Instantiate(prefab, tileContainer) : new GameObject($"Tile_{position.x}_{position.y}");
            if (prefab == null)
            {
                tileObj.transform.SetParent(tileContainer, false);
                tileObj.name = $"Tile_{position.x}_{position.y}";
            }
            else
            {
                string key = GetVisualKey(tile);
                tileObj.name = $"Tile_{position.x}_{position.y}_{key}";
                currentVisualKeyByPos[position] = key;
            }
            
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

            // Ensure correct prefab is used for this tile; recreate if necessary
            string desiredKey = GetVisualKey(tile);
            string currentKey = currentVisualKeyByPos.ContainsKey(position) ? currentVisualKeyByPos[position] : null;
            if (desiredKey != currentKey)
            {
                // Destroy old and instantiate new prefab
                if (tileObj != null)
                {
                    DestroyImmediate(tileObj);
                }
                var prefab = GetPrefabForTile(tile);
                var newObj = prefab != null ? Instantiate(prefab, tileContainer) : new GameObject($"Tile_{position.x}_{position.y}");
                newObj.transform.localPosition = GetLocalPosition(position);
                newObj.name = prefab != null ? $"Tile_{position.x}_{position.y}_{desiredKey}" : $"Tile_{position.x}_{position.y}";
                tileObjects[position] = newObj;
                currentVisualKeyByPos[position] = desiredKey;
                tileObj = newObj;
            }

            // Normalize scale
            tileObj.transform.localScale = Vector3.one * tileSize;
        }

        string GetVisualKey(Tile tile)
        {
            if (tile == null) return "none";
            // Map ColorId to a semantic key
            switch (tile.ColorId)
            {
                case 0: return "attack";
                case 1: return "crit";
                case 2: return "heal";
                case 3: return "seal";
                case 4: return "mana";
                case 5: return "exp";
                default: return "attack"; // fallback
            }
        }

        GameObject GetPrefabForTile(Tile tile)
        {
            if (tile == null) return null;
            switch (GetVisualKey(tile))
            {
                case "attack": return attackTilePrefab;
                case "crit":   return critTilePrefab;
                case "heal":   return healTilePrefab;
                case "seal":   return sealTilePrefab;
                case "mana":   return manaTilePrefab;
                case "exp":    return expTilePrefab;
                default: return attackTilePrefab;
            }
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
		
		// Animation APIs
		public IEnumerator AnimateSwap(Vector2Int a, Vector2Int b, float duration = 0.18f)
		{
			if (!tileObjects.ContainsKey(a) || !tileObjects.ContainsKey(b)) yield break;
			var goA = tileObjects[a];
			var goB = tileObjects[b];
			var posA = GetLocalPosition(a);
			var posB = GetLocalPosition(b);
			var seq = DOTween.Sequence();
			seq.Join(goA.transform.DOLocalMove(posB, duration).SetEase(Ease.InOutSine));
			seq.Join(goB.transform.DOLocalMove(posA, duration).SetEase(Ease.InOutSine));
			yield return seq.WaitForCompletion();
		}

		public IEnumerator AnimateSwapBack(Vector2Int a, Vector2Int b, float duration = 0.18f)
		{
			// simply animate back to their own cells
			yield return AnimateSwap(a, b, duration);
		}

		public IEnumerator AnimateClear(IEnumerable<Vector2Int> positions, float duration = 0.15f)
		{
			var seq = DOTween.Sequence();
			foreach (var pos in positions)
			{
				if (!tileObjects.ContainsKey(pos)) continue;
				var go = tileObjects[pos];
				if (go == null) continue;
				var sr = go.GetComponent<SpriteRenderer>();
				var s = DOTween.Sequence();
				s.Join(go.transform.DOScale(0.2f, duration));
				if (sr != null) s.Join(sr.DOFade(0f, duration));
				s.OnComplete(() =>
				{
					// keep object but invisible; UpdateVisuals will manage active state
					go.transform.localScale = Vector3.one * tileSize;
					if (sr != null) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1f);
					go.SetActive(false);
				});
				seq.Join(s);
			}
			yield return seq.WaitForCompletion();
		}

		public IEnumerator AnimateFall(IEnumerable<Vector2Int> toPositions, float baseDuration = 0.18f)
		{
			var seq = DOTween.Sequence();
			float step = tileSize + spacing;
			foreach (var to in toPositions)
			{
				if (!tileObjects.ContainsKey(to)) continue;
				var go = tileObjects[to];
				if (go == null) continue;
				var target = GetLocalPosition(to);
				// start a bit above then fall to target
				go.transform.localPosition = target + Vector3.up * (step * 1.0f);
				seq.Join(go.transform.DOLocalMove(target, baseDuration).SetEase(Ease.InQuad));
			}
			yield return seq.WaitForCompletion();
		}

		public IEnumerator AnimateSpawn(IEnumerable<Vector2Int> positions, float duration = 0.2f)
		{
			var seq = DOTween.Sequence();
			float step = tileSize + spacing;
			foreach (var pos in positions)
			{
				if (!tileObjects.ContainsKey(pos)) continue;
				var go = tileObjects[pos];
				if (go == null) continue;
				var target = GetLocalPosition(pos);
				go.SetActive(true);
				go.transform.localPosition = target + Vector3.up * (step * 1.5f);
				seq.Join(go.transform.DOLocalMove(target, duration).SetEase(Ease.OutCubic));
			}
			yield return seq.WaitForCompletion();
		}
    }
}
