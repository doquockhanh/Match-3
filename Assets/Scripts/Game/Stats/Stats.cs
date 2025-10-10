using UnityEngine;

public class Stats : MonoBehaviour
{
    public string Name { get; set; }
    public int Hp { get; private set; }
    public int Attack { get; set; }
    public int Shield { get; private set; }

    public Stats(string name, int hp, int attack, int shield = 0)
    {
        Name = name;
        Hp = Mathf.Max(0, hp);
        Attack = Mathf.Max(0, attack);
        Shield = Mathf.Max(0, shield);
    }

    public virtual void TakeDamage(int damage, Stats attacker = null)
    {
        if (damage <= 0 || Hp <= 0) return;

        float mult = 1f;
        if (attacker is PlayerStats p)
        {
            bool isCrit = Random.value < Mathf.Clamp01(p.CritChance);
            if (isCrit) mult *= Mathf.Max(1f, p.CritDamage);
            mult *= 1f + Mathf.Max(0f, p.DamageAmp);
        }

        int incoming = Mathf.Max(0, Mathf.RoundToInt(damage * mult));
        int absorb = Mathf.Min(Shield, incoming);
        Shield -= absorb;
        int hpDmg = incoming - absorb;
        if (hpDmg > 0) Hp = Mathf.Max(0, Hp - hpDmg);
    }

    public virtual void AttackTarget(Stats target)
    {
        if (target == null || Attack <= 0) return;
        target.TakeDamage(Attack, this);
    }

    public virtual void Heal(int amount)
    {
        if (amount <= 0 || Hp <= 0) return;
        Hp += amount;
    }

    public virtual void AddShield(int amount)
    {
        if (amount <= 0 || Hp <= 0) return;
        Shield += amount;
    }
}


