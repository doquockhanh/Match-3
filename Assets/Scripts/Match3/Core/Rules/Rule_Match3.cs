using System.Collections.Generic;
using UnityEngine;

namespace Match3.Core.Rules
{
    public class Rule_Match3 : IMatchRule
    {
        public MatchAction Evaluate(Match match)
        {
            if (match.Positions.Count == 3)
            {
                return new MatchAction(MatchActionType.Remove, match.Positions);
            }
            
            return null;
        }
    }
}

