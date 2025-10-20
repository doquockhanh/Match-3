using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Match3.Core;

namespace Match3.UI
{
    public class MatchInfoItemTemplate : MonoBehaviour
    {
        [Header("UI Components - Assign these in prefab")]
        public Image runeIcon;
        public TextMeshProUGUI scoreText;
        public TextMeshProUGUI runeTypeText;
        
        [Header("Animation Settings")]
        public float scaleAnimationDuration = 0.3f;
        public float fadeAnimationDuration = 0.2f;
        
        private RuneType runeType;
        private float currentScore;
        
        private void Awake()
        {
            // Tự động tìm components nếu chưa được assign
            if (runeIcon == null)
                runeIcon = GetComponentInChildren<Image>();
            
            if (scoreText == null)
                scoreText = GetComponentInChildren<TextMeshProUGUI>();
            
            if (runeTypeText == null)
            {
                var texts = GetComponentsInChildren<TextMeshProUGUI>();
                if (texts.Length > 1)
                    runeTypeText = texts[1];
            }
        }
        
        public void Initialize(RuneType type, Sprite icon, float initialScore)
        {
            runeType = type;
            currentScore = initialScore;
            
            if (runeIcon != null)
                runeIcon.sprite = icon;
            
            if (runeTypeText != null)
                runeTypeText.text = type.ToString();
            
            UpdateDisplay();
        }
        
        public void AddScore(float amount)
        {
            currentScore += amount;
            UpdateDisplay();
        }
        
        public void RemoveScore(float amount)
        {
            currentScore = Mathf.Max(0, currentScore - amount);
            UpdateDisplay();
        }
        
        public float GetScore()
        {
            return currentScore;
        }
        
        private void UpdateDisplay()
        {
            if (scoreText != null)
                scoreText.text = currentScore.ToString("F1");
        }
    }
}
