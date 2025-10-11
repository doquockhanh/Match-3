using UnityEngine;

[System.Serializable]
public class FloatingTextPreset
{
    [Header("Text Settings")]
    public float size = 0.3f;
    public Color color = Color.white;
    
    [Header("Animation Settings")]
    public FloatingText.FloatingType type = FloatingText.FloatingType.FloatUp;
    public float duration = 1f;
    public float moveDistance = 50f;
    
    [Header("Easing")]
    public DG.Tweening.Ease moveEase = DG.Tweening.Ease.OutQuad;
    public DG.Tweening.Ease fadeEase = DG.Tweening.Ease.OutQuad;
}
