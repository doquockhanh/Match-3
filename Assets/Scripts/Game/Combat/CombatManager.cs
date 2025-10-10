using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;
using Match3;

public class CombatManager : MonoBehaviour
{
    [Header("Combat Settings")]
    public int currentRound = 1;
    public int maxRounds = 10;
    public int playerMoveCount = 3;

    [Header("References")]
    public GameManager gameManager;
    public PlayerStats playerStats;

    [Header("Round Data")]
    public List<RoundData> roundDataList = new List<RoundData>();

    [Header("Spawning")]
    public Transform[] enemySpawnPoints;
    public List<EnemyPrefabEntry> enemyPrefabs = new List<EnemyPrefabEntry>();

    private List<EnemyStats> currentEnemies = new List<EnemyStats>();
    private List<GameObject> currentEnemyObjects = new List<GameObject>();
    private bool isPlayerTurn = true;
    private int currentMoveCount = 0;
    private bool isCombatActive = false;
    private List<Match> pendingMatches = new List<Match>();

    public enum CombatState
    {
        PlayerTurn,
        EnemyTurn
    }

    public CombatState currentState = CombatState.PlayerTurn;

    void Start()
    {
        if (roundDataList == null || roundDataList.Count < 0) {
            Debug.LogError("Round data list is not set");
            return;
        }

        roundDataList[0].enemies.ForEach(enemy => {
            var enemyObject = Instantiate(enemyPrefabs.Find(prefab => prefab.key == enemy.prefabKey).prefab, enemySpawnPoints[0]);
            currentEnemies.Add(enemyObject.GetComponent<EnemyStats>());
            currentEnemyObjects.Add(enemyObject);
        });
    }

    private void EnemyAction() {
        foreach (var enemy in currentEnemies) {
            enemy.AttackTarget(playerStats);
        }
        NextTurn();
    }

    private void PlayerAction() {
        EnemyStats randomEnemy = currentEnemies[Random.Range(0, currentEnemies.Count)];
        playerStats.AttackTarget(randomEnemy);
        NextTurn();
    }

    private void MatchAction() {
        
    }

    public void NextTurn() {
        if (currentState == CombatState.PlayerTurn) {
            currentState = CombatState.EnemyTurn;
        } else {
            currentState = CombatState.PlayerTurn;
        }

        switch (currentState) {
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
