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
        public Transform RuneContainer;
        // Legacy single prefab is replaced by per-type prefabs
        [Header("Rune Prefabs by Type (ColorId → Type)")]
        public GameObject attackRunePrefab; // ColorId 0 - Attack
        public GameObject critRunePrefab;   // ColorId 1 - Crit
        public GameObject healRunePrefab;   // ColorId 2 - Heal
        public GameObject defenceRunePrefab;   // ColorId 3 - Defence
        public GameObject manaRunePrefab;   // ColorId 4 - Mana
        public GameObject expRunePrefab;    // ColorId 5 - Exp
        public float RuneSize = 1f;
        public float spacing = 0.1f;
        
        private Board board;
        private Dictionary<Vector2Int, GameObject> RuneObjects;
        // Track which visual key is currently instantiated at a position to allow swapping prefabs when type changes
        private Dictionary<Vector2Int, string> currentVisualKeyByPos;
        public Board Board => board;
        
        public Dictionary<Vector2Int, GameObject> GetRuneObjects()
        {
            return RuneObjects;
        }
        
        public void Initialize(Board board)
        {
            this.board = board;
            RuneObjects = new Dictionary<Vector2Int, GameObject>();
            currentVisualKeyByPos = new Dictionary<Vector2Int, string>();
            CreateRuneObjects();
        }
        
        void CreateRuneObjects()
        {
            // Xóa Runes cũ
            foreach (var kvp in RuneObjects)
            {
                if (kvp.Value != null)
                    DestroyImmediate(kvp.Value);
            }
            RuneObjects.Clear();
            currentVisualKeyByPos.Clear();
            
            // Tạo Runes mới
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    CreateRuneObject(pos);
                }
            }
        }
        
        void CreateRuneObject(Vector2Int position)
        {
            // Instantiate based on the Rune type at this position
            var Rune = board.GetRune(position);

            var prefab = GetPrefabForRune(Rune);
            var RuneObj = prefab != null ? Instantiate(prefab, RuneContainer) : new GameObject($"Rune_{position.x}_{position.y}");
            if (prefab == null)
            {
                RuneObj.transform.SetParent(RuneContainer, false);
                RuneObj.name = $"Rune_{position.x}_{position.y}";
            }
            else
            {
                string key = GetVisualKey(Rune);
                RuneObj.name = $"Rune_{position.x}_{position.y}_{key}";
                currentVisualKeyByPos[position] = key;
            }
            
            // Đặt vị trí - sử dụng local position trong RuneContainer
            var localPos = GetLocalPosition(position);
            RuneObj.transform.localPosition = localPos;
            
            // Lưu reference
            RuneObjects[position] = RuneObj;
            
            // Đảm bảo Rune được active
            RuneObj.SetActive(true);
            
            UpdateRuneVisual(position);
        }
        
        public Vector3 GetLocalPosition(Vector2Int boardPos)
        {
            float RuneSpacing = RuneSize + spacing;
            float x = boardPos.x * RuneSpacing;
            float y = boardPos.y * RuneSpacing;
            
            return new Vector3(x, y, 0);
        }
        
        public Vector3 GetWorldPosition(Vector2Int boardPos)
        {
            // Sử dụng local position và chuyển sang world position
            Vector3 localPos = GetLocalPosition(boardPos);
            return RuneContainer.TransformPoint(localPos);
        }
        
        public void UpdateVisuals()
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    UpdateRuneVisual(pos);
                }
            }
        }
        
        void UpdateRuneVisual(Vector2Int position)
        {
            if (!RuneObjects.ContainsKey(position))
                return;
                
            var RuneObj = RuneObjects[position];
            var Rune = board.GetRune(position);
            
            // Cập nhật position của Rune
            RuneObj.transform.localPosition = GetLocalPosition(position);
            
            if (Rune == null)
            {
                // Nếu Rune null, ẩn Rune
                RuneObj.SetActive(false);
                return;
            }
            
            RuneObj.SetActive(true);

            // Ensure correct prefab is used for this Rune; recreate if necessary
            string desiredKey = GetVisualKey(Rune);
            string currentKey = currentVisualKeyByPos.ContainsKey(position) ? currentVisualKeyByPos[position] : null;
            if (desiredKey != currentKey)
            {
                // Destroy old and instantiate new prefab
                if (RuneObj != null)
                {
                    DestroyImmediate(RuneObj);
                }
                var prefab = GetPrefabForRune(Rune);
                var newObj = prefab != null ? Instantiate(prefab, RuneContainer) : new GameObject($"Rune_{position.x}_{position.y}");
                newObj.transform.localPosition = GetLocalPosition(position);
                newObj.name = prefab != null ? $"Rune_{position.x}_{position.y}_{desiredKey}" : $"Rune_{position.x}_{position.y}";
                RuneObjects[position] = newObj;
                currentVisualKeyByPos[position] = desiredKey;
                RuneObj = newObj;
            }

            // Normalize scale
            RuneObj.transform.localScale = Vector3.one * RuneSize;
        }

        string GetVisualKey(Rune Rune)
        {
            if (Rune == null) return "none";
            // Mapping trực tiếp từ ColorId sang RuneType
            RuneType runeType = (RuneType)Rune.ColorId;
            return GetVisualKeyFromRuneType(runeType);
        }
        
        string GetVisualKeyFromRuneType(RuneType runeType)
        {
            switch (runeType)
            {
                case RuneType.Attack: return "attack";
                case RuneType.Crit: return "crit";
                case RuneType.Heal: return "heal";
                case RuneType.Defence: return "defence";
                case RuneType.Mana: return "mana";
                case RuneType.Exp: return "exp";
                default: return "attack";
            }
        }

        GameObject GetPrefabForRune(Rune Rune)
        {
            if (Rune == null) return null;
            switch (GetVisualKey(Rune))
            {
                case "attack": return attackRunePrefab;
                case "crit":   return critRunePrefab;
                case "heal":   return healRunePrefab;
                case "defence":   return defenceRunePrefab;
                case "mana":   return manaRunePrefab;
                case "exp":    return expRunePrefab;
                default: return attackRunePrefab;
            }
        }
        
        public Vector2Int GetBoardPosition(Vector3 worldPosition)
        {
            Vector3 localPos = RuneContainer.InverseTransformPoint(worldPosition);
            
            float RuneSpacing = RuneSize + spacing;
            
            int x = Mathf.RoundToInt(localPos.x / RuneSpacing);
            int y = Mathf.RoundToInt(localPos.y / RuneSpacing);
            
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
			if (!RuneObjects.ContainsKey(a) || !RuneObjects.ContainsKey(b)) yield break;
			var goA = RuneObjects[a];
			var goB = RuneObjects[b];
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
				if (!RuneObjects.ContainsKey(pos)) continue;
				var go = RuneObjects[pos];
				if (go == null) continue;
				var sr = go.GetComponent<SpriteRenderer>();
				var s = DOTween.Sequence();
				s.Join(go.transform.DOScale(0.2f, duration));
				if (sr != null) s.Join(sr.DOFade(0f, duration));
				s.OnComplete(() =>
				{
					// keep object but invisible; UpdateVisuals will manage active state
					go.transform.localScale = Vector3.one * RuneSize;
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
			float step = RuneSize + spacing;
			foreach (var to in toPositions)
			{
				if (!RuneObjects.ContainsKey(to)) continue;
				var go = RuneObjects[to];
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
			float step = RuneSize + spacing;
			foreach (var pos in positions)
			{
				if (!RuneObjects.ContainsKey(pos)) continue;
				var go = RuneObjects[pos];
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
