using System.Collections.Generic;
using UnityEngine;
using Match3;
using UnityEngine.UI;
using Match3.Core;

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
    public Match3.UI.MatchInfoPanel matchInfoPanel;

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
        playerActionButton.gameObject.SetActive(false);

        List<MatchData> matches = gameManager.GetMatchedAndClear();

        Dictionary<RuneType, float> runeTypeScores = new Dictionary<RuneType, float>();

        foreach (MatchData match in matches)
        {
            if (!runeTypeScores.ContainsKey(match.RuneType))
            {
                runeTypeScores[match.RuneType] = 0f;
            }
            runeTypeScores[match.RuneType] += match.GetScore();
        }

        foreach (KeyValuePair<RuneType, float> kvp in runeTypeScores)
        {
            RuneType runeType = kvp.Key;
            float totalScore = kvp.Value;

            switch (runeType)
            {
                case RuneType.Attack:
                    int damage = Mathf.RoundToInt(totalScore * player.stats.Attack);
                    CombatUnit target = currentEnemies[Random.Range(0, currentEnemies.Count)];
                    await player.Attack(target, damage);
                    
                    // Update panel - giảm điểm attack đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;

                case RuneType.Defence:
                    int shield = Mathf.RoundToInt(totalScore * 5);
                    player.stats.AddShield(shield);
                    
                    // Update panel - giảm điểm defence đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;

                case RuneType.Heal:
                    // Hồi máu cho player
                    int heal = Mathf.RoundToInt(totalScore * 8);
                    player.stats.Heal(heal);
                    
                    // Update panel - giảm điểm heal đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;

                case RuneType.Mana:
                    PlayerStats playerStatsMana = player.stats as PlayerStats;
                    if (playerStatsMana != null)
                        playerStatsMana.AddMana(Mathf.RoundToInt(totalScore * 10));
                    
                    // Update panel - giảm điểm mana đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;

                case RuneType.Crit:
                    // Tăng critical hit chance
                    PlayerStats playerStats = player.stats as PlayerStats;
                    if (playerStats != null)
                        playerStats.AddCritChance(totalScore * 0.1f);
                    Debug.Log($"Crit: +{totalScore * 0.1f}% crit chance");
                    
                    // Update panel - giảm điểm crit đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;

                case RuneType.Exp:
                    // Tăng experience
                    Debug.Log($"Exp: +{totalScore} exp");
                    
                    // Update panel - giảm điểm exp đã sử dụng
                    if (matchInfoPanel != null)
                        matchInfoPanel.RemoveMatchInfo(runeType, totalScore);
                    break;
            }
        }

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
