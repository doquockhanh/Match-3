using UnityEngine;

public class PlayerStats : Stats
{
    public int Mana { get; private set; }
    public float CritChance { get; set; } = 0f;   // 0..1
    public float CritDamage { get; set; } = 1f;   // 1 = 100%
    public float DamageAmp { get; set; } = 0f;    // 0.2 = +20%
    public float HealShieldBonus { get; set; } = 0f; // 0.2 = +20%

    public PlayerStats(string name, int hp, int attack, int mana = 0, int shield = 0)
        : base(name, hp, attack, shield)
    {
        Mana = Mathf.Max(0, mana);
    }

    public void AddMana(int amount)
    {
        if (amount <= 0) return;
        Mana += amount;
    }

    public override void Heal(int amount)
    {
        if (amount <= 0) return;
        float mult = 1f + Mathf.Max(0f, HealShieldBonus);
        base.Heal(Mathf.RoundToInt(amount * mult));
    }

    public override void AddShield(int amount)
    {
        if (amount <= 0) return;
        float mult = 1f + Mathf.Max(0f, HealShieldBonus);
        base.AddShield(Mathf.RoundToInt(amount * mult));
    }
}


