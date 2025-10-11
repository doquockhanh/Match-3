using Match3.Core;

namespace Match3
{
    public class MatchData
    {
        public int MatchType { get; set; } // 3, 4, 5
        public RuneType RuneType { get; set; }
        
        public MatchData(int matchType, RuneType runeType)
        {
            MatchType = matchType;
            RuneType = runeType;
        }
        
        public float GetScore()
        {
            float baseScore = 1;
            switch (MatchType)
            {
                case 3: return baseScore * 1f;
                case 4: return baseScore * 1.5f;
                case 5: return baseScore * 2.5f;
                default: return baseScore;
            }
        }
    }
}
