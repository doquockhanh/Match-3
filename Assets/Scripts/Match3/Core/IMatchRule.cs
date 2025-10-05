using System.Collections.Generic;

namespace Match3.Core
{
    public interface IMatchRule
    {
        MatchAction Evaluate(Match match);
    }
}

