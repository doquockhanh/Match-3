using System.Collections.Generic;
using UnityEngine;
using Match3;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    [Header("Combat Settings")]
    public int currentRound = 1;
    public int maxRounds = 10;
    public int playerMoveCount = 3;

    [Header("References")]
    public GameManager gameManager;
    public CombatUnit player;
    public Button playerActionButton;

    [Header("Round Data")]
    public List<RoundData> roundDataList = new List<RoundData>();

    [Header("Spawning")]
    public Transform[] enemySpawnPoints;
    public List<EnemyPrefabEntry> enemyPrefabs = new List<EnemyPrefabEntry>();

    private List<CombatUnit> currentEnemies = new List<CombatUnit>();
    private List<GameObject> currentEnemyObjects = new List<GameObject>();

    public enum CombatState
    {
        PlayerTurn,
        EnemyTurn
    }

    public CombatState currentState = CombatState.PlayerTurn;

    void Start()
    {
        if (roundDataList == null || roundDataList.Count < 0)
        {
            Debug.LogError("Round data list is not set");
            return;
        }

        for (int i = 0; i < roundDataList[0].enemies.Count; i++)
        {
            var enemy = roundDataList[0].enemies[i];
            var enemyObject = Instantiate(enemyPrefabs.Find(prefab => prefab.key == enemy.prefabKey).prefab, enemySpawnPoints[i]);
            CombatUnit combatUnit = enemyObject.GetComponent<CombatUnit>();
            combatUnit.stats.Hp = enemy.hp;
            combatUnit.stats.Attack = enemy.attack;
            combatUnit.stats.Shield = enemy.shield;
            currentEnemies.Add(combatUnit);
            currentEnemyObjects.Add(enemyObject);
        };

        playerActionButton.onClick.AddListener(PlayerAction);
        playerActionButton.gameObject.SetActive(false);
        MatchAction();
    }

    private async void EnemyAction()
    {
        foreach (var enemy in currentEnemies)
        {
            await enemy.Attack(player);
        }
        NextTurn();
    }

    private async void PlayerAction()
    {
        playerActionButton.gameObject.SetActive(true);
        CombatUnit randomEnemy = currentEnemies[Random.Range(0, currentEnemies.Count)];
        await player.Attack(randomEnemy);
        NextTurn();
    }

    private void MatchAction()
    {
        gameManager.SetMove(playerMoveCount);
        playerActionButton.gameObject.SetActive(true);
    }

    public void NextTurn()
    {
        if (currentState == CombatState.PlayerTurn)
        {
            currentState = CombatState.EnemyTurn;
        }
        else
        {
            currentState = CombatState.PlayerTurn;
        }

        switch (currentState)
        {
            case CombatState.PlayerTurn:
                MatchAction();
                break;
            case CombatState.EnemyTurn:
                EnemyAction();
                break;
        }
    }
}

[System.Serializable]
public class EnemyPrefabEntry
{
    public string key;
    public GameObject prefab;
}
