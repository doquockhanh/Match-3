using UnityEngine;
using TMPro;
using DG.Tweening;

public class FloatingText : MonoBehaviour
{
    [Header("Components")]
    public TextMeshProUGUI textComponent;
    private Canvas canvas;
    
    [Header("Animation Settings")]
    public float duration = 1f;
    public float moveDistance = 2f;
    public Ease moveEase = Ease.OutQuad;
    public Ease fadeEase = Ease.OutQuad;
    
    private Vector3 startPosition;
    private bool isActive = false;
    
    public enum FloatingType
    {
        FloatUp,           // Bay lên thẳng
        FloatUpFade,       // Bay lên và mờ dần
        FloatUpBounce,     // Bay lên rồi rơi xuống
        FloatDiagonal,     // Bay chéo lên
        FloatSway,         // Bay lên kèm lắc lư
        FloatSpiral,       // Bay lên theo đường xoắn
        FloatPulse,        // Bay lên kèm nhấp nháy
        FloatWave          // Bay lên theo sóng
    }
    
    void Awake()
    {
        if (textComponent == null)
            textComponent = GetComponent<TextMeshProUGUI>();
        
        // Tự động lấy canvas từ parent
        canvas = GetComponentInParent<Canvas>();
        
        // Đảm bảo canvas được setup đúng cho world space
        if (canvas != null)
        {
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 100;
        }
    }
    
    public void ShowText(string content, Vector3 worldPosition, FloatingType type, float size = 18f, Color color = default)
    {
        if (color == default) color = Color.white;
        
        textComponent.text = content;
        textComponent.fontSize = size;
        textComponent.color = color;
        
        // Đặt vị trí trực tiếp trong world space
        transform.position = worldPosition;
        
        startPosition = transform.position;
        isActive = true;
        
        gameObject.SetActive(true);
        
        PlayAnimation(type);
    }
    
    public void ShowText(string content, Vector3 worldPosition, FloatingTextPreset preset)
    {
        textComponent.text = content;
        textComponent.fontSize = preset.size;
        textComponent.color = preset.color;
        
        // Cập nhật animation settings từ preset
        duration = preset.duration;
        moveDistance = preset.moveDistance;
        moveEase = preset.moveEase;
        fadeEase = preset.fadeEase;
        
        // Đặt vị trí trực tiếp trong world space
        transform.position = worldPosition;
        
        startPosition = transform.position;
        isActive = true;
        
        gameObject.SetActive(true);
        
        PlayAnimation(preset.type);
    }
    
    void PlayAnimation(FloatingType type)
    {
        transform.localScale = Vector3.one;
        textComponent.alpha = 1f;
        
        switch (type)
        {
            case FloatingType.FloatUp:
                FloatUp();
                break;
            case FloatingType.FloatUpFade:
                FloatUpFade();
                break;
            case FloatingType.FloatUpBounce:
                FloatUpBounce();
                break;
            case FloatingType.FloatDiagonal:
                FloatDiagonal();
                break;
            case FloatingType.FloatSway:
                FloatSway();
                break;
            case FloatingType.FloatSpiral:
                FloatSpiral();
                break;
            case FloatingType.FloatPulse:
                FloatPulse();
                break;
            case FloatingType.FloatWave:
                FloatWave();
                break;
        }
    }
    
    void FloatUp()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatUpFade()
    {
        var sequence = DOTween.Sequence();
        sequence.Join(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatUpBounce()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration * 0.6f).SetEase(Ease.OutQuad));
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance * 0.3f, duration * 0.4f).SetEase(Ease.InQuad));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatDiagonal()
    {
        var sequence = DOTween.Sequence();
        Vector3 diagonalTarget = startPosition + new Vector3(moveDistance * 0.5f, moveDistance, 0f);
        sequence.Append(transform.DOMove(diagonalTarget, duration).SetEase(moveEase));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatSway()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        sequence.Join(transform.DORotate(new Vector3(0, 0, 15f), duration * 0.5f).SetEase(Ease.InOutSine));
        sequence.Append(transform.DORotate(new Vector3(0, 0, -15f), duration * 0.5f).SetEase(Ease.InOutSine));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatSpiral()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        sequence.Join(transform.DORotate(new Vector3(0, 0, 360f), duration).SetEase(Ease.Linear));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatPulse()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        sequence.Join(transform.DOScale(Vector3.one * 1.2f, duration * 0.3f).SetEase(Ease.OutQuad));
        sequence.Append(transform.DOScale(Vector3.one * 0.8f, duration * 0.7f).SetEase(Ease.InQuad));
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void FloatWave()
    {
        var sequence = DOTween.Sequence();
        sequence.Append(transform.DOMove(startPosition + Vector3.up * moveDistance, duration).SetEase(moveEase));
        
        // Tạo hiệu ứng sóng bằng cách di chuyển qua lại
        for (int i = 0; i < 3; i++)
        {
            float waveTime = duration / 6f;
            sequence.Append(transform.DOMoveX(startPosition.x + moveDistance * 0.2f, waveTime).SetEase(Ease.InOutSine));
            sequence.Append(transform.DOMoveX(startPosition.x - moveDistance * 0.2f, waveTime).SetEase(Ease.InOutSine));
        }
        
        sequence.Join(textComponent.DOFade(0f, duration).SetEase(fadeEase));
        sequence.OnComplete(() => ReturnToPool());
    }
    
    void ReturnToPool()
    {
        isActive = false;
        gameObject.SetActive(false);
        FloatingTextManager.Instance.ReturnToPool(this);
    }
}
