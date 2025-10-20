using UnityEngine;
using TMPro;

public class PlayerStatsPanel : MonoBehaviour
{
    [Header("UI References")]
    public Transform hp;
    public Transform attack;
    public Transform shield;
    public Transform mana;
    public Transform critChance;
    public Transform critDamage;
    public Transform damageAmp;
    public Transform healShieldBonus;

    [Header("References")]
    public CombatUnit player;

    private PlayerStats playerStats;

    void Start()
    {
        if (player != null && player.stats is PlayerStats)
        {
            playerStats = player.stats as PlayerStats;
            UpdateStatsDisplay();
        }
    }

    void Update()
    {
        if (playerStats != null)
        {
            UpdateStatsDisplay();
        }
    }

    void UpdateStatsDisplay()
    {
        if (playerStats == null) return;

        if (hp != null)
        {
            TextMeshProUGUI[] texts = hp.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"HP";
            texts[1].text = $"{playerStats.Hp}/{playerStats.MaxHp}";
        }

        if (attack != null)
        {
            TextMeshProUGUI[] texts = attack.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Base Attack";
            texts[1].text = $"{playerStats.Attack}";
        }

        if (shield != null)
        {
            TextMeshProUGUI[] texts = shield.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Shield";
            texts[1].text = $"{playerStats.Shield}";
        }

        if (mana != null)
        {
            TextMeshProUGUI[] texts = mana.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Mana";
            texts[1].text = $"{playerStats.Mana}";
        }

        if (critChance != null)
        {
            TextMeshProUGUI[] texts = critChance.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Crit Chance";
            texts[1].text = $"{playerStats.CritChance:P1}";
        }

        if (critDamage != null)
        {
            TextMeshProUGUI[] texts = critDamage.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Crit Damage";
            texts[1].text = $"{playerStats.CritDamage:P0}";
        }

        if (damageAmp != null)
        {
            TextMeshProUGUI[] texts = damageAmp.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Damage Amp";
            texts[1].text = $"{playerStats.DamageAmp:P1}";
        }

        if (healShieldBonus != null)
        {
            TextMeshProUGUI[] texts = healShieldBonus.GetComponentsInChildren<TextMeshProUGUI>();
            texts[0].text = $"Heal/Shield Bonus";
            texts[1].text = $"{playerStats.HealShieldBonus:P1}";
        }
    }
}
