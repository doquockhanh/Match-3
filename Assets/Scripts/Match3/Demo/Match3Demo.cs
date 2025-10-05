using UnityEngine;
using UnityEngine.UI;
using Match3.Core;

namespace Match3.Demo
{
    public class Match3Demo : MonoBehaviour
    {
        [Header("UI References")]
        public Button resetButton;
        public Button printBoardButton;
        public Text statusText;
        
        private GameManager gameManager;
        
        void Start()
        {
            gameManager = FindObjectOfType<GameManager>();
            SetupUI();
        }
        
        void SetupUI()
        {
            if (resetButton != null)
                resetButton.onClick.AddListener(ResetGame);
                
            if (printBoardButton != null)
                printBoardButton.onClick.AddListener(PrintBoard);
                
            UpdateStatus("Game Ready - Click tiles to swap!");
        }
        
        void ResetGame()
        {
            if (gameManager != null)
            {
                // Restart game
                gameManager.Start();
                UpdateStatus("Game Reset!");
            }
        }
        
        void PrintBoard()
        {
            if (gameManager != null)
            {
                gameManager.PrintBoard();
                UpdateStatus("Board printed to console");
            }
        }
        
        void UpdateStatus(string message)
        {
            if (statusText != null)
                statusText.text = message;
        }
        
        void Update()
        {
            // Có thể thêm keyboard shortcuts
            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetGame();
            }
            
            if (Input.GetKeyDown(KeyCode.P))
            {
                PrintBoard();
            }
        }
    }
}
