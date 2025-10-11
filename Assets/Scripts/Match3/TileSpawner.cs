using UnityEngine;
using Match3.Core;

namespace Match3
{
    public class RuneSpawner : MonoBehaviour
    {
        private Board board;
        private int colorCount;
        private System.Random random;
        
        public void Initialize(Board board, int colorCount)
        {
            this.board = board;
            this.colorCount = colorCount;
            random = new System.Random();
        }
        
        public Rune CreateRandomRune(Vector2Int position)
        {
            int colorId = random.Next(0, colorCount);
            int RuneId = position.x * board.Height + position.y; // Unique ID
            RuneType runeType = GetRuneTypeFromColorId(colorId);
            return new Rune(RuneId, colorId, runeType);
        }
        
        public Rune CreateRune(int colorId, RuneType type = RuneType.Attack)
        {
            int RuneId = random.Next(1000, 9999); // Random unique ID
            return new Rune(RuneId, colorId, type);
        }
        
        private RuneType GetRuneTypeFromColorId(int colorId)
        {
            switch (colorId)
            {
                case 0: return RuneType.Attack;
                case 1: return RuneType.Defence;
                case 2: return RuneType.Heal;
                case 3: return RuneType.Mana;
                case 4: return RuneType.Crit;
                case 5: return RuneType.Exp;
                default: return RuneType.Attack;
            }
        }
        
        public void FillEmptyPositions()
        {
            // Chỉ fill các vị trí trống ở phía trên (sau khi gravity)
            for (int x = 0; x < board.Width; x++)
            {
                for (int y = 0; y < board.Height; y++)
                {
                    var pos = new Vector2Int(x, y);
                    if (board.GetRune(pos) == null)
                    {
                        var Rune = CreateRandomRune(pos);
                        board.SetRune(pos, Rune);
                    }
                }
            }
            
            // Kiểm tra và loại bỏ matches ngay lập tức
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
                        var newRune = CreateRandomRune(pos);
                        board.SetRune(pos, newRune);
                    }
                }
                matches = board.FindMatches();
            }
        }
    }
}
