using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Match3.Core;

namespace Match3.UI
{
    public class MatchAnimationController : MonoBehaviour
    {
        [Header("Animation Settings")]
        public float animationDuration = 1f;
        public Ease animationEase = Ease.OutCubic;
        public float iconScale = 0.5f;
        
        [Header("References")]
        public BoardController boardController;
        public MatchInfoPanel matchInfoPanel;
        
        [Header("Rune Type Icons")]
        public Sprite attackIcon;
        public Sprite critIcon;
        public Sprite healIcon;
        public Sprite defenceIcon;
        public Sprite manaIcon;
        public Sprite expIcon;
        
        private List<GameObject> activeIcons = new List<GameObject>();
        
        public void AnimateMatchesToPanel(List<MatchData> matches)
        {
            StartCoroutine(AnimateMatchesCoroutine(matches));
        }
        
        private IEnumerator AnimateMatchesCoroutine(List<MatchData> matches)
        {
            foreach (var match in matches)
            {
                // Tạo icon di chuyển
                GameObject movingIcon = CreateMovingIcon(match.RuneType);
                if (movingIcon == null) continue;
                
                // Lấy vị trí bắt đầu (từ board)
                Vector3 startPos = GetRandomBoardPosition();
                movingIcon.transform.position = startPos;
                
                // Lấy vị trí kết thúc (đến panel)
                Vector3 endPos = matchInfoPanel.transform.position;
                
                // Animation di chuyển
                Sequence animSequence = DOTween.Sequence();
                animSequence.Append(movingIcon.transform.DOMove(endPos, animationDuration).SetEase(animationEase));
                animSequence.Join(movingIcon.transform.DOScale(iconScale, animationDuration));
                animSequence.OnComplete(() => {
                    // Khi animation hoàn thành, thêm vào panel và xóa icon
                    matchInfoPanel.AddMatchInfo(match.RuneType, match.GetScore());
                    Destroy(movingIcon);
                    activeIcons.Remove(movingIcon);
                });
                
                // Delay giữa các animation
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        private GameObject CreateMovingIcon(RuneType runeType)
        {
            GameObject iconObj = new GameObject($"MovingIcon_{runeType}");
            iconObj.transform.SetParent(transform);
            
            // Thêm SpriteRenderer
            SpriteRenderer spriteRenderer = iconObj.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = GetRuneIcon(runeType);
            spriteRenderer.sortingOrder = 10; // Đảm bảo hiển thị trên cùng
            
            // Scale ban đầu
            iconObj.transform.localScale = Vector3.one;
            
            activeIcons.Add(iconObj);
            return iconObj;
        }
        
        private Vector3 GetRandomBoardPosition()
        {
            if (boardController == null) return Vector3.zero;
            
            // Lấy vị trí ngẫu nhiên trên board
            int randomX = Random.Range(0, boardController.Board.Width);
            int randomY = Random.Range(0, boardController.Board.Height);
            Vector2Int randomPos = new Vector2Int(randomX, randomY);
            
            return boardController.GetWorldPosition(randomPos);
        }
        
        private Sprite GetRuneIcon(RuneType runeType)
        {
            switch (runeType)
            {
                case RuneType.Attack: return attackIcon;
                case RuneType.Crit: return critIcon;
                case RuneType.Heal: return healIcon;
                case RuneType.Defence: return defenceIcon;
                case RuneType.Mana: return manaIcon;
                case RuneType.Exp: return expIcon;
                default: return attackIcon;
            }
        }
        
        public void ClearAllActiveIcons()
        {
            foreach (var icon in activeIcons)
            {
                if (icon != null)
                    Destroy(icon);
            }
            activeIcons.Clear();
        }
    }
}
