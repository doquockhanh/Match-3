using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("UI References")]
    public Image healthFill;
    public TextMeshProUGUI healthText;
    
    [Header("References")]
    public CombatUnit enemy;
    
    private Stats enemyStats;
    private int maxHp;
    
    void Start()
    {
        if (enemy != null && enemy.stats != null)
        {
            enemyStats = enemy.stats;
            maxHp = enemyStats.Hp;
            UpdateHealthDisplay();
        }
    }
    
    void Update()
    {
        if (enemyStats != null)
        {
            UpdateHealthDisplay();
        }
    }
    
    void UpdateHealthDisplay()
    {
        if (enemyStats == null) return;
        
        float healthPercent = (float)enemyStats.Hp / maxHp;
        
        if (healthFill != null)
            healthFill.fillAmount = healthPercent;
            
        if (healthText != null)
            healthText.text = $"{enemyStats.Hp}/{maxHp}";
    }
}
