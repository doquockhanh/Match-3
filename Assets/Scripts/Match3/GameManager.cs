using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;
using Match3.Core.Rules;
using Match3.Animation;

namespace Match3
{
    public class GameManager : MonoBehaviour
    {
        [Header("Board Settings")]
        public int boardWidth = 8;
        public int boardHeight = 8;
        public int colorCount = 6;
        
        [Header("Debug Settings")]
        public float matchDelay = 1.0f;
        public float gravityDelay = 0.5f;
        public bool enableDebugDelays = true;
        
        [Header("References")]
        public BoardController boardController;
        public TileSpawner tileSpawner;
        public GravityHandler gravityHandler;
        public InputHandler inputHandler;
        public AnimationController animationController;
        public VisualEffects visualEffects;
        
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
            animationController.Initialize(boardController);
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
            
            // Animate swap TRƯỚC (tiles di chuyển từ vị trí cũ đến vị trí mới)
            yield return StartCoroutine(animationController.AnimateSwap(from, to));
            
            // Thực hiện swap logic SAU animation
            board.Swap(from, to);
            boardController.UpdateVisuals();
            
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
                yield return StartCoroutine(animationController.AnimateSwap(to, from));
                board.Swap(from, to);
                boardController.UpdateVisuals();
            }
            
            isProcessing = false;
        }
        
        IEnumerator ProcessMatches(List<Match> matches)
        {
            Debug.Log($"Processing {matches.Count} matches...");
            
            // Animate match effects
            yield return StartCoroutine(animationController.AnimateMatches(matches));
            
            // Collect positions to destroy
            var destroyPositions = new List<Vector2Int>();
            foreach (var match in matches)
            {
                destroyPositions.AddRange(match.Positions);
            }
            
            // Animate destroy
            yield return StartCoroutine(animationController.AnimateDestroy(destroyPositions));
            
            // Resolve matches (rules sẽ xử lý special tiles)
            var actions = matchResolver.Resolve(matches);
            
            // Apply actions
            board.ApplyActions(actions);
            boardController.UpdateVisuals();
            
            // Debug delay trước khi xử lý gravity
            if (enableDebugDelays)
            {
                Debug.Log("Waiting before gravity...");
                yield return new WaitForSeconds(gravityDelay);
            }
            
            // Xử lý gravity với animation
            yield return StartCoroutine(ProcessGravityWithAnimation());
            
            // Debug delay trước khi kiểm tra matches mới
            if (enableDebugDelays)
            {
                Debug.Log("Waiting before checking new matches...");
                yield return new WaitForSeconds(matchDelay);
            }
            
            // Kiểm tra matches mới
            var newMatches = board.FindMatches();
            if (newMatches.Count > 0)
            {
                Debug.Log($"Found {newMatches.Count} new matches, continuing...");
                yield return StartCoroutine(ProcessMatches(newMatches));
            }
            else
            {
                Debug.Log("No more matches found, ending processing.");
                // Không có matches mới, kết thúc processing
                isProcessing = false;
            }
        }
        
        Vector2Int GetCenterPosition(List<Vector2Int> positions)
        {
            int sumX = 0, sumY = 0;
            foreach (var pos in positions)
            {
                sumX += pos.x;
                sumY += pos.y;
            }
            return new Vector2Int(sumX / positions.Count, sumY / positions.Count);
        }
        
        IEnumerator ProcessGravityWithAnimation()
        {
            // Xử lý gravity logic
            yield return StartCoroutine(gravityHandler.ProcessGravity());
            
            // Lấy dữ liệu cho animation
            var fallData = gravityHandler.GetLastFallData();
            var spawnData = gravityHandler.GetLastSpawnData();
            
            // Tạo combined animation cho cả tiles cũ và mới
            var allFallPositions = new List<Vector2Int>();
            var allTargetPositions = new List<Vector3>();
            
            // Thêm tiles cũ rơi xuống
            if (fallData.positions.Count > 0)
            {
                for (int i = 0; i < fallData.positions.Count; i++)
                {
                    allFallPositions.Add(fallData.positions[i]);
                    var localPos = boardController.transform.InverseTransformPoint(fallData.targetPositions[i]);
                    allTargetPositions.Add(localPos);
                }
            }
            
            // Thêm tiles mới rơi từ trên xuống
            if (spawnData.positions.Count > 0)
            {
                for (int i = 0; i < spawnData.positions.Count; i++)
                {
                    var spawnPos = spawnData.positions[i];
                    allFallPositions.Add(spawnPos);
                    
                    // Tính vị trí bắt đầu từ trên (ngoài màn hình)
                    var targetLocalPos = boardController.transform.InverseTransformPoint(
                        boardController.GetWorldPosition(spawnPos));
                    var startPos = new Vector3(targetLocalPos.x, targetLocalPos.y + 3f, targetLocalPos.z);
                    allTargetPositions.Add(startPos);
                }
            }
            
            // Tạo tiles mới trước khi animate
            if (spawnData.positions.Count > 0)
            {
                foreach (var pos in spawnData.positions)
                {
                    var tile = tileSpawner.CreateRandomTile(pos);
                    board.SetTile(pos, tile);
                }
                boardController.UpdateVisuals();
            }
            
            // Animate tất cả tiles cùng lúc
            if (allFallPositions.Count > 0)
            {
                yield return StartCoroutine(animationController.AnimateCombinedGravity(
                    allFallPositions, allTargetPositions, fallData.positions.Count));
            }
            
            boardController.UpdateVisuals();
        }
        
        [ContextMenu("Print Board")]
        public void PrintBoard()
        {
            board.PrintBoard();
        }
        
        [ContextMenu("Toggle Debug Delays")]
        public void ToggleDebugDelays()
        {
            enableDebugDelays = !enableDebugDelays;
            Debug.Log($"Debug delays: {(enableDebugDelays ? "ON" : "OFF")}");
        }
        
        [ContextMenu("Set Match Delay 0.5s")]
        public void SetMatchDelayHalf()
        {
            matchDelay = 0.5f;
            Debug.Log($"Match delay set to {matchDelay}s");
        }
        
        [ContextMenu("Set Match Delay 1.0s")]
        public void SetMatchDelayOne()
        {
            matchDelay = 1.0f;
            Debug.Log($"Match delay set to {matchDelay}s");
        }
        
        [ContextMenu("Set Match Delay 2.0s")]
        public void SetMatchDelayTwo()
        {
            matchDelay = 2.0f;
            Debug.Log($"Match delay set to {matchDelay}s");
        }
        
        void Update()
        {
            // Debug controls với phím tắt
            if (Input.GetKeyDown(KeyCode.D))
            {
                ToggleDebugDelays();
            }
            
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SetMatchDelayHalf();
            }
            
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SetMatchDelayOne();
            }
            
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SetMatchDelayTwo();
            }
        }
    }
}
