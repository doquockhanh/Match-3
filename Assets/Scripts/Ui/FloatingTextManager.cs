using UnityEngine;
using System.Collections.Generic;

public class FloatingTextManager : MonoBehaviour
{
    [Header("Prefab Settings")]
    public GameObject floatingTextPrefab;
    public Canvas worldCanvas;
    public int poolSize = 20;
    
    [Header("Presets")]
    public FloatingTextPreset damagePreset;
    public FloatingTextPreset healPreset;
    public FloatingTextPreset critPreset;
    public FloatingTextPreset manaPreset;
    public FloatingTextPreset shieldPreset;
    
    private Queue<FloatingText> pool = new Queue<FloatingText>();
    private List<FloatingText> activeTexts = new List<FloatingText>();
    
    public static FloatingTextManager Instance { get; private set; }
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializePool();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void InitializePool()
    {
        if (worldCanvas == null)
        {
            Debug.LogError("World Canvas is not assigned!");
            return;
        }
        
        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(floatingTextPrefab, worldCanvas.transform);
            FloatingText floatingText = obj.GetComponent<FloatingText>();
            obj.SetActive(false);
            pool.Enqueue(floatingText);
        }
    }
    
    public void ShowText(string content, Vector3 worldPosition, FloatingTextPreset preset)
    {
        FloatingText floatingText = GetFromPool();
        if (floatingText != null)
        {
            floatingText.ShowText(content, worldPosition, preset);
            activeTexts.Add(floatingText);
        }
    }
    
    public void ShowText(string content, Vector3 worldPosition, float size, Color color, FloatingText.FloatingType type)
    {
        FloatingText floatingText = GetFromPool();
        if (floatingText != null)
        {
            floatingText.ShowText(content, worldPosition, type, size, color);
            activeTexts.Add(floatingText);
        }
    }
    
    public void ShowDamage(Vector3 worldPosition, int damage)
    {
        ShowText($"-{damage}", worldPosition, damagePreset);
    }
    
    public void ShowHeal(Vector3 worldPosition, int heal)
    {
        ShowText($"+{heal}", worldPosition, healPreset);
    }
    
    public void ShowCrit(Vector3 worldPosition, int damage)
    {
        ShowText($"CRIT! {damage}", worldPosition, critPreset);
    }
    
    public void ShowMana(Vector3 worldPosition, int mana)
    {
        ShowText($"+{mana} Mana", worldPosition, manaPreset);
    }
    
    public void ShowShield(Vector3 worldPosition, int shield)
    {
        ShowText($"+{shield} Shield", worldPosition, shieldPreset);
    }
    
    FloatingText GetFromPool()
    {
        if (pool.Count > 0)
        {
            return pool.Dequeue();
        }
        else
        {
            // Tạo thêm nếu pool hết
            GameObject obj = Instantiate(floatingTextPrefab, worldCanvas.transform);
            FloatingText floatingText = obj.GetComponent<FloatingText>();
            return floatingText;
        }
    }
    
    public void ReturnToPool(FloatingText floatingText)
    {
        if (activeTexts.Contains(floatingText))
        {
            activeTexts.Remove(floatingText);
        }
        pool.Enqueue(floatingText);
    }
}
