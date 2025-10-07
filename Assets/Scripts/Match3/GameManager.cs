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

        [Header("Debug Settings")]
        public float matchDelay = 1.0f;
        public float gravityDelay = 0.5f;
        public bool enableDebugDelays = true;

        [Header("References")]
        public BoardController boardController;
        public TileSpawner tileSpawner;
        public GravityHandler gravityHandler;
        public InputHandler inputHandler;
        [Header("Animation")]
        public Match3AnimationConfig animationConfig;

        private Board board;
        private MatchResolver matchResolver;
        private bool isProcessing = false;
        private AnimationPlayerDOTween animationPlayer;

        void Start()
        {
            InitializeGame();
        }

        void InitializeGame()
        {
            board = new Board(boardWidth, boardHeight);

            matchResolver = new MatchResolver();
            matchResolver.AddRule(new Rule_Match3());
            matchResolver.AddRule(new Rule_Match4_Line());
            matchResolver.AddRule(new Rule_Match5_Line());

            tileSpawner.Initialize(board, colorCount);
            gravityHandler.Initialize(board);

            FillInitialBoard();

            boardController.Initialize(board);
            inputHandler.Initialize(board, OnTileSwap);

            if (animationConfig == null)
            {
                animationConfig = ScriptableObject.CreateInstance<Match3AnimationConfig>();
            }
            animationPlayer = new AnimationPlayerDOTween(boardController, animationConfig);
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

            RemoveInitialMatches();
        }

        void RemoveInitialMatches()
        {
            int safety = 100; // tránh loop vô hạn
            var matches = board.FindMatches();

            while (matches.Count > 0 && safety-- > 0)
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

            if (safety <= 0)
            {
                Debug.LogWarning("RemoveInitialMatches exceeded safety limit! Possible logic issue in FindMatches().");
            }
        }

        void OnTileSwap(Vector2Int from, Vector2Int to)
        {
            if (isProcessing) return;

            // kiểm tra 2 tile có liền kề không
            if (Mathf.Abs(from.x - to.x) + Mathf.Abs(from.y - to.y) != 1)
                return;

            StartCoroutine(ProcessSwap(from, to));
        }

        IEnumerator ProcessSwap(Vector2Int from, Vector2Int to)
        {
            isProcessing = true;

            // Animate swap via action batch
            var swapBatch = new List<IGameAction> { new SwapAction(from, to) };
            yield return animationPlayer.PlayBatchAsync(swapBatch).AsIEnumerator();

            // Apply logical swap
            board.Swap(from, to);
            boardController.UpdateVisuals();

            var matches = board.FindMatches();

            if (matches.Count > 0)
            {
                yield return StartCoroutine(ProcessMatchChains(matches));
            }
            else
            {
                // không có match → revert swap
                // revert visual
                var revertBatch = new List<IGameAction> { new SwapAction(from, to) };
                yield return animationPlayer.PlayBatchAsync(revertBatch).AsIEnumerator();
                // revert logic
                board.Swap(from, to);
                boardController.UpdateVisuals();
            }

            isProcessing = false;
        }

        IEnumerator ProcessMatchChains(List<Match> initialMatches)
        {
            var matches = initialMatches;

            while (matches.Count > 0)
            {
                yield return StartCoroutine(ProcessMatches(matches));

                if (enableDebugDelays)
                    yield return new WaitForSeconds(matchDelay);

                matches = board.FindMatches();
            }

            Debug.Log("No more matches found, end of chain.");
        }

        IEnumerator ProcessMatches(List<Match> matches)
        {
            Debug.Log($"Processing {matches.Count} matches...");

            // Resolve theo rule
            var actions = matchResolver.Resolve(matches);
            board.ApplyActions(actions);

            // Animate clear via action
            var clearPositions = new List<Vector2Int>();
            foreach (var m in matches) clearPositions.AddRange(m.Positions);
            var clearBatch = new List<IGameAction> { new ClearAction(clearPositions) };
            yield return animationPlayer.PlayBatchAsync(clearBatch).AsIEnumerator();

            boardController.UpdateVisuals();

            if (enableDebugDelays)
                yield return new WaitForSeconds(gravityDelay);

            // xử lý gravity & spawn
            yield return StartCoroutine(ProcessGravityAndSpawn());
        }

        IEnumerator ProcessGravityAndSpawn()
        {
            // xử lý rơi logic
            yield return StartCoroutine(gravityHandler.ProcessGravity());

            var emptyPositions = gravityHandler.GetEmptyPositionsAfterGravity();

            if (emptyPositions != null && emptyPositions.Count > 0)
            {
                foreach (var pos in emptyPositions)
                {
                    var tile = tileSpawner.CreateRandomTile(pos);
                    board.SetTile(pos, tile);
                }

                boardController.UpdateVisuals();
                // Animate fall & spawn via actions
                var fallTo = gravityHandler.GetLastFallData()?.toPositions;
                var batch = new List<IGameAction>();
                if (fallTo != null && fallTo.Count > 0)
                {
                    foreach (var to in fallTo) batch.Add(new FallAction(to));
                }
                if (emptyPositions.Count > 0)
                {
                    batch.Add(new SpawnAction(emptyPositions));
                }
                if (batch.Count > 0)
                {
                    yield return animationPlayer.PlayBatchAsync(batch).AsIEnumerator();
                }
            }
        }
    }
}
