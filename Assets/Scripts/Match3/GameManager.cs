using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;
using Match3.Core.Rules;

namespace Match3
{
    public class GameManager : MonoBehaviour
    {
        [Header("Board Settings")]
        public int boardWidth = 8;
        public int boardHeight = 8;
        public int colorCount = 6;
        
        [Header("References")]
        public BoardController boardController;
        public TileSpawner tileSpawner;
        public GravityHandler gravityHandler;
        public InputHandler inputHandler;
        
        private Board board;
        private MatchResolver matchResolver;
        private bool isProcessing = false;
        
        public void Start()
        {
            InitializeGame();
        }
        
        void InitializeGame()
        {
            // Tạo board
            board = new Board(boardWidth, boardHeight);
            
            // Tạo resolver với rules
            matchResolver = new MatchResolver();
            matchResolver.AddRule(new Rule_Match3());
            matchResolver.AddRule(new Rule_Match4_Line());
            matchResolver.AddRule(new Rule_Match5_Line());
            
            // Khởi tạo các component
            tileSpawner.Initialize(board, colorCount);
            gravityHandler.Initialize(board);
            
            // Tạo board ban đầu TRƯỚC khi khởi tạo BoardController
            FillInitialBoard();
            
            // Khởi tạo BoardController sau khi đã có tiles
            boardController.Initialize(board);
            inputHandler.Initialize(board, OnTileSwap);
        }
        
        void FillInitialBoard()
        {
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    var pos = new Vector2Int(x, y);
                    var tile = tileSpawner.CreateRandomTile(pos);
                    board.SetTile(pos, tile);
                }
            }
            
            // Loại bỏ matches ban đầu
            RemoveInitialMatches();
        }
        
        void RemoveInitialMatches()
        {
            var matches = board.FindMatches();
            while (matches.Count > 0)
            {
                foreach (var match in matches)
                {
                    foreach (var pos in match.Positions)
                    {
                        var newTile = tileSpawner.CreateRandomTile(pos);
                        board.SetTile(pos, newTile);
                    }
                }
                matches = board.FindMatches();
            }
        }
        
        void OnTileSwap(Vector2Int from, Vector2Int to)
        {
            if (isProcessing) 
            {
                return;
            }
            
            StartCoroutine(ProcessSwap(from, to));
        }
        
        IEnumerator ProcessSwap(Vector2Int from, Vector2Int to)
        {
            isProcessing = true;
            
            // Thực hiện swap
            board.Swap(from, to);
            boardController.UpdateVisuals();
            
            yield return new WaitForSeconds(0.3f);
            
            // Kiểm tra matches
            var matches = board.FindMatches();
            if (matches.Count > 0)
            {
                // Xử lý matches
                yield return StartCoroutine(ProcessMatches(matches));
            }
            else
            {
                // Swap lại nếu không có match
                board.Swap(from, to);
                boardController.UpdateVisuals();
            }
            
            isProcessing = false;
        }
        
        IEnumerator ProcessMatches(List<Match> matches)
        {
            // Resolve matches
            var actions = matchResolver.Resolve(matches);
            
            // Apply actions
            board.ApplyActions(actions);
            boardController.UpdateVisuals();
            
            yield return new WaitForSeconds(0.5f);
            
            // Xử lý gravity
            yield return StartCoroutine(gravityHandler.ProcessGravity());
            boardController.UpdateVisuals();
            
            yield return new WaitForSeconds(0.3f);
            
            // Kiểm tra matches mới
            var newMatches = board.FindMatches();
            if (newMatches.Count > 0)
            {
                yield return StartCoroutine(ProcessMatches(newMatches));
            }
            else
            {
                // Không có matches mới, kết thúc processing
                isProcessing = false;
            }
        }
        
        [ContextMenu("Print Board")]
        public void PrintBoard()
        {
            board.PrintBoard();
        }
    }
}
