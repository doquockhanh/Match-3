using UnityEngine;

public class PlayerStats : Stats
{
    public int Mana;
    public int MaxHp;
    public float CritChance;   // 0..1
    public float CritDamage;   // 1 = 100%
    public float DamageAmp;    // 0.2 = +20%
    public float HealShieldBonus; // 0.2 = +20%

    public PlayerStats(string name, int hp, int attack, int mana = 0, int shield = 0)
        : base(name, hp, attack, shield)
    {
        Mana = Mathf.Max(0, mana);
        MaxHp = Mathf.Max(0, hp);
    }

    public void AddMana(int amount)
    {
        if (amount <= 0) return;
        Mana += amount;
    }
    
    public void AddCritChance(float amount)
    {
        if (amount <= 0) return;
        CritChance = Mathf.Clamp01(CritChance + amount);
    }

    public override void Heal(int amount)
    {
        // not heal more than max hp
        if (Hp + amount > MaxHp) amount = MaxHp - Hp;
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


