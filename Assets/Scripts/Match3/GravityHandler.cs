using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Match3.Core;

namespace Match3
{
    [System.Serializable]
    public class FallData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
        public List<Vector3> targetPositions = new List<Vector3>();
        public List<Vector2Int> toPositions = new List<Vector2Int>();
    }

    [System.Serializable]
    public class SpawnData
    {
        public List<Vector2Int> positions = new List<Vector2Int>();
    }

    public class GravityHandler : MonoBehaviour
    {
        private Board board;
        private RuneSpawner RuneSpawner;
        private FallData lastFallData;
        private SpawnData lastSpawnData;
        public BoardController boardController;

        public void Initialize(Board board)
        {
            this.board = board;
            RuneSpawner = GetComponent<RuneSpawner>();

            if (boardController == null)
                boardController = GetComponent<BoardController>();
        }

        public IEnumerator ProcessGravity()
        {
            lastFallData = new FallData();
            lastSpawnData = new SpawnData();

            bool hasMoved = true;
            int maxIterations = board.Height;
            int iterations = 0;

            // Bước 1: xử lý gravity cho các Rune hiện có
            while (hasMoved && iterations < maxIterations)
            {
                hasMoved = false;
                iterations++;

                for (int x = 0; x < board.Width; x++)
                {
                    for (int y = 0; y < board.Height - 1; y++)
                    {
                        var currentPos = new Vector2Int(x, y);
                        var abovePos = new Vector2Int(x, y + 1);

                        var currentRune = board.GetRune(currentPos);
                        var aboveRune = board.GetRune(abovePos);

                        if (currentRune == null && aboveRune != null)
                        {
                            board.SetRune(currentPos, aboveRune);
                            board.SetRune(abovePos, null);
                            hasMoved = true;

                            lastFallData.positions.Add(abovePos);
                            lastFallData.targetPositions.Add(GetLocalPosition(currentPos));
                            lastFallData.toPositions.Add(currentPos);
                        }
                    }
                }

                if (hasMoved)
                    yield return null;
            }

            // Bước 2: xác định vị trí trống (để spawn Rune mới)
            var emptyPositions = GetEmptyPositions();
            lastSpawnData.positions.AddRange(emptyPositions);
        }

        Vector3 GetLocalPosition(Vector2Int boardPos)
        {
            // Dựa vào BoardController để lấy vị trí chính xác
            if (boardController != null)
                return boardController.GetLocalPosition(boardPos);

            // fallback
            float RuneSpacing = 1.1f;
            return new Vector3(boardPos.x * RuneSpacing, boardPos.y * RuneSpacing, 0);
        }

        List<Vector2Int> GetEmptyPositions()
        {
            var emptyPositions = new List<Vector2Int>();
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (board.GetRune(pos) == null)
                        emptyPositions.Add(pos);
                }
            }
            return emptyPositions;
        }

        public List<Vector2Int> GetEmptyPositionsAfterGravity()
        {
            if (lastSpawnData == null || lastSpawnData.positions == null)
                return new List<Vector2Int>();

            return new List<Vector2Int>(lastSpawnData.positions);
        }

        public FallData GetLastFallData() => lastFallData;
        public SpawnData GetLastSpawnData() => lastSpawnData;

        public bool HasGravityToProcess()
        {
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height - 1; y++)
                {
                    var currentPos = new Vector2Int(x, y);
                    var abovePos = new Vector2Int(x, y + 1);

                    var currentRune = board.GetRune(currentPos);
                    var aboveRune = board.GetRune(abovePos);

                    if (currentRune == null && aboveRune != null)
                        return true;
                }
            }
            return false;
        }
    }
}
