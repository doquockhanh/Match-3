using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;

namespace Match3.Animation
{
    public class AnimationController : MonoBehaviour
    {
        private BoardController boardController;
        private Dictionary<Vector2Int, GameObject> tileObjects;
        
        public void Initialize(BoardController boardController)
        {
            this.boardController = boardController;
            tileObjects = boardController.GetTileObjects();
        }
        
        public IEnumerator AnimateSwap(Vector2Int from, Vector2Int to)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateMatches(List<Match> matches)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateDestroy(List<Vector2Int> positions)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateGravity(List<Vector2Int> fromPositions, List<Vector3> toPositions)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateCombinedGravity(List<Vector2Int> allPositions, List<Vector3> allTargetPositions, int existingTilesCount)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateSpawn(List<Vector2Int> positions)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        public IEnumerator AnimateSpecialTileCreation(Vector2Int position, TileType tileType)
        {
            // Không có animation, chỉ return ngay
            yield return null;
        }
        
        GameObject GetTileObject(Vector2Int position)
        {
            if (tileObjects != null && tileObjects.ContainsKey(position))
                return tileObjects[position];
            return null;
        }
        
        public void StopAllAnimations()
        {
            // Không có animation để dừng
        }
    }
}
