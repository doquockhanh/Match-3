using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Match3.Core;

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

        [Header("Move Limit Settings")]
        public bool limitMoveBoard = false;
        public int initMoveCount = 10;
        public UnityEvent<int> OnMoveCountChanged;

        [Header("Auto Shuffle Settings")]
        public bool enableAutoShuffle = true;
        public int maxShuffleTimes = -1; // -1 = không giới hạn
        public float shuffleDelay = 1.0f;
        public int maxShuffleAttempts = 10; // Giới hạn số lần shuffle liên tiếp

        [Header("References")]
        public BoardController boardController;
        public RuneSpawner RuneSpawner;
        public GravityHandler gravityHandler;
        public InputHandler inputHandler;
        [Header("Animation")]
        public Match3AnimationConfig animationConfig;
        public Match3.UI.MatchAnimationController matchAnimationController;

        private Board board;
        private MatchResolver matchResolver;
        private bool isProcessing = false;
        private AnimationPlayerDOTween animationPlayer;
        private List<MatchData> matchedData = new List<MatchData>();
        private int currentMoveCount;
        private int shuffleCount = 0;
        private int currentShuffleAttempts = 0;

        public Board Board => board;
        public int CurrentMoveCount => currentMoveCount;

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

            RuneSpawner.Initialize(board, colorCount);
            gravityHandler.Initialize(board);

            FillInitialBoard();

            boardController.Initialize(board);
            inputHandler.Initialize(board, OnRuneSwap);

            // Kiểm tra shuffle sau khi khởi tạo board
            if (enableAutoShuffle)
            {
                StartCoroutine(CheckAndShuffleAfterInit());
            }

            if (animationConfig == null)
            {
                animationConfig = ScriptableObject.CreateInstance<Match3AnimationConfig>();
            }
            animationPlayer = new AnimationPlayerDOTween(boardController, animationConfig);

            currentMoveCount = initMoveCount;
            OnMoveCountChanged?.Invoke(currentMoveCount);
        }

        void FillInitialBoard()
        {
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    var pos = new Vector2Int(x, y);
                    var Rune = RuneSpawner.CreateRandomRune(pos);
                    board.SetRune(pos, Rune);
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
                        var newRune = RuneSpawner.CreateRandomRune(pos);
                        board.SetRune(pos, newRune);
                    }
                }

                matches = board.FindMatches();
            }

            if (safety <= 0)
            {
                Debug.LogWarning("RemoveInitialMatches exceeded safety limit! Possible logic issue in FindMatches().");
            }
        }

        void OnRuneSwap(Vector2Int from, Vector2Int to)
        {
            if (isProcessing) return;

            if (limitMoveBoard && currentMoveCount <= 0)
            {
                GameEvents.ShowNotice("Out of Moves");
                return;
            }


            // kiểm tra 2 Rune có liền kề không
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
                if (limitMoveBoard)
                {
                    currentMoveCount--;
                    OnMoveCountChanged?.Invoke(currentMoveCount);
                }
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

            // Kiểm tra và xử lý auto shuffle nếu cần
            if (enableAutoShuffle)
            {
                yield return StartCoroutine(CheckAndShuffleIfNeeded());
            }
        }

        IEnumerator ProcessMatches(List<Match> matches)
        {
            Debug.Log($"Processing {matches.Count} matches...");

            // Lưu thông tin match vào danh sách
            List<MatchData> currentMatches = new List<MatchData>();
            foreach (var match in matches)
            {
                if (match.Positions.Count > 0)
                {
                    var firstRune = board.GetRune(match.Positions[0]);
                    if (firstRune != null)
                    {
                        // Mapping trực tiếp từ ColorId sang RuneType
                        RuneType runeType = (RuneType)firstRune.ColorId;
                        var matchData = new MatchData(match.Positions.Count, runeType);
                        matchedData.Add(matchData);
                        currentMatches.Add(matchData);
                    }
                }
            }

            // Trigger animation nếu có matchAnimationController
            if (matchAnimationController != null && currentMatches.Count > 0)
            {
                matchAnimationController.AnimateMatchesToPanel(currentMatches);
            }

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
                    var Rune = RuneSpawner.CreateRandomRune(pos);
                    board.SetRune(pos, Rune);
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

        void OnDrawGizmos()
        {
            // Dựa vào số hàng cột ở đây, và Runesize và spacing ở boardController để vẽ gizmos
            if (boardController == null || boardController.RuneContainer == null)
                return;

            float RuneSize = boardController.RuneSize;
            float spacing = boardController.spacing;
            float step = RuneSize + spacing;

            // Vẽ khung tổng thể của board
            Vector3 boardSize = new Vector3(
                Mathf.Max(0, boardWidth) * step,
                Mathf.Max(0, boardHeight) * step,
                0.01f
            );
            Vector3 boardCenterLocal = new Vector3(
                (boardWidth - 1) * step * 0.5f,
                (boardHeight - 1) * step * 0.5f,
                0f
            );
            Vector3 boardCenterWorld = boardController.RuneContainer.TransformPoint(boardCenterLocal);

            Color prev = Gizmos.color;
            Gizmos.color = new Color(0.2f, 0.8f, 1f, 1f);
            Gizmos.DrawWireCube(boardCenterWorld, boardSize);

            // Vẽ từng ô
            Gizmos.color = new Color(1f, 1f, 1f, 0.7f);
            Vector3 cellSize = new Vector3(RuneSize, RuneSize, 0.005f);
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    Vector3 localPos = new Vector3(x * step, y * step, 0f);
                    Vector3 worldPos = boardController.RuneContainer.TransformPoint(localPos);
                    Gizmos.DrawWireCube(worldPos, cellSize);
                }
            }

            Gizmos.color = prev;
        }

        public void SetMove(int moveCount)
        {
            currentMoveCount = moveCount;
            OnMoveCountChanged?.Invoke(currentMoveCount);
        }

        public void AddMove(int moveCount)
        {
            currentMoveCount += moveCount;
            OnMoveCountChanged?.Invoke(currentMoveCount);
        }

        public List<MatchData> GetMatched()
        {
            return new List<MatchData>(matchedData);
        }

        public List<MatchData> GetMatchedAndClear()
        {
            var result = new List<MatchData>(matchedData);
            matchedData.Clear();
            return result;
        }

        IEnumerator CheckAndShuffleIfNeeded()
        {
            // Kiểm tra xem có còn swap tiềm năng không
            if (!HasPotentialSwaps())
            {
                // Kiểm tra giới hạn shuffle
                if (maxShuffleTimes == -1 || shuffleCount < maxShuffleTimes)
                {
                    Debug.Log($"Không còn swap tiềm năng, bắt đầu shuffle lần {shuffleCount + 1}");
                    yield return StartCoroutine(ShuffleBoardWithRetry());
                }
                else
                {
                    Debug.Log("Đã đạt giới hạn shuffle tối đa");
                }
            }
        }

        IEnumerator CheckAndShuffleAfterInit()
        {
            // Reset shuffle attempts cho lần khởi tạo
            currentShuffleAttempts = 0;
            yield return StartCoroutine(CheckAndShuffleIfNeeded());
        }

        bool HasPotentialSwaps()
        {
            // Kiểm tra tất cả các vị trí liền kề để tìm swap tiềm năng
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    var pos = new Vector2Int(x, y);

                    // Kiểm tra swap với ô bên phải
                    if (x < boardWidth - 1)
                    {
                        var rightPos = new Vector2Int(x + 1, y);
                        if (WouldCreateMatch(pos, rightPos))
                            return true;
                    }

                    // Kiểm tra swap với ô bên dưới
                    if (y < boardHeight - 1)
                    {
                        var downPos = new Vector2Int(x, y + 1);
                        if (WouldCreateMatch(pos, downPos))
                            return true;
                    }
                }
            }

            return false;
        }

        bool WouldCreateMatch(Vector2Int from, Vector2Int to)
        {
            // Tạm thời swap để kiểm tra
            board.Swap(from, to);
            var matches = board.FindMatches();
            bool hasMatch = matches.Count > 0;

            // Revert swap
            board.Swap(from, to);

            return hasMatch;
        }

        IEnumerator ShuffleBoardWithRetry()
        {
            currentShuffleAttempts++;

            // Kiểm tra giới hạn shuffle attempts
            if (currentShuffleAttempts > maxShuffleAttempts)
            {
                Debug.LogError($"Đã vượt quá giới hạn shuffle attempts ({maxShuffleAttempts}). Game over!");
                HandleGameOver();
                yield break;
            }

            GameEvents.ShowNotice("No Moves! About to Shuffling...");
            yield return StartCoroutine(ShuffleBoard());

            // Loại bỏ matches sau shuffle (không tính điểm cho player)
            RemoveInitialMatchesAfterShuffle();

            // Kiểm tra lại xem có potential moves không
            if (!HasPotentialSwaps())
            {
                yield return StartCoroutine(ShuffleBoardWithRetry());
            }
            else
            {
                // Reset shuffle attempts khi thành công
                currentShuffleAttempts = 0;
            }
        }

        IEnumerator ShuffleBoard()
        {
            shuffleCount++;

            if (shuffleDelay > 0)
                yield return new WaitForSeconds(shuffleDelay);

            // Tạo danh sách tất cả runes hiện tại
            var allRunes = new List<Rune>();
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    var pos = new Vector2Int(x, y);
                    var rune = board.GetRune(pos);
                    if (rune != null)
                        allRunes.Add(rune);
                }
            }

            // Xáo trộn danh sách runes
            for (int i = 0; i < allRunes.Count; i++)
            {
                var temp = allRunes[i];
                int randomIndex = Random.Range(i, allRunes.Count);
                allRunes[i] = allRunes[randomIndex];
                allRunes[randomIndex] = temp;
            }

            // Đặt lại runes đã xáo trộn
            int runeIndex = 0;
            for (int x = 0; x < boardWidth; x++)
            {
                for (int y = 0; y < boardHeight; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (runeIndex < allRunes.Count)
                    {
                        board.SetRune(pos, allRunes[runeIndex]);
                        runeIndex++;
                    }
                }
            }

            // Cập nhật visuals
            boardController.UpdateVisuals();
        }

        void RemoveInitialMatchesAfterShuffle()
        {
            int safety = 100; // tránh loop vô hạn
            var matches = board.FindMatches();

            while (matches.Count > 0 && safety-- > 0)
            {
                foreach (var match in matches)
                {
                    foreach (var pos in match.Positions)
                    {
                        var newRune = RuneSpawner.CreateRandomRune(pos);
                        board.SetRune(pos, newRune);
                    }
                }

                matches = board.FindMatches();
            }

            if (safety <= 0)
            {
                Debug.LogWarning("RemoveInitialMatchesAfterShuffle exceeded safety limit!");
            }

            // Cập nhật visuals sau khi loại bỏ matches
            boardController.UpdateVisuals();
        }

        void HandleGameOver()
        {
            Debug.Log("Game Over - Không thể tạo potential moves!");
            // TODO: Implement game over logic
            // Có thể gọi event hoặc method để thông báo game over
        }
    }
}
