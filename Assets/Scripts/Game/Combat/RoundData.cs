using System.Collections.Generic;

[System.Serializable]
public class RoundData
{
    public int roundNumber;
    public List<EnemyData> enemies;
    
    public RoundData(int round, List<EnemyData> enemyList)
    {
        roundNumber = round;
        enemies = enemyList;
    }
}

[System.Serializable]
public class EnemyData
{
    public string name;
    public int hp;
    public int attack;
    public int shield;
    public string prefabKey; // optional key to select prefab
    
    public EnemyData(string enemyName, int enemyHp, int enemyAttack, int enemyShield = 0, string prefabKey = null)
    {
        name = enemyName;
        hp = enemyHp;
        attack = enemyAttack;
        shield = enemyShield;
        this.prefabKey = prefabKey;
    }
}
