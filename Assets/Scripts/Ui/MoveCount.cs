using UnityEngine;
using TMPro;
using Match3;

public class MoveCount : MonoBehaviour
{
    public TextMeshProUGUI moveCountText;
    public GameManager gameManager;

    void Start()
    {   
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
        }
        gameManager.OnMoveCountChanged.AddListener(UpdateMoveCount);
    }

    public void UpdateMoveCount(int moveCount)
    {
        moveCountText.text = moveCount.ToString();
    }
}