using System.Collections.Generic;
using System.Linq;

namespace Match3.Core
{
    public class MatchResolver
    {
        private List<IMatchRule> rules;
        
        public MatchResolver()
        {
            rules = new List<IMatchRule>();
        }
        
        public void AddRule(IMatchRule rule)
        {
            rules.Add(rule);
        }
        
        public void RemoveRule(IMatchRule rule)
        {
            rules.Remove(rule);
        }
        
        public List<MatchAction> Resolve(List<Match> matches)
        {
            var actions = new List<MatchAction>();
            
            foreach (var match in matches)
            {
                foreach (var rule in rules)
                {
                    var action = rule.Evaluate(match);
                    if (action != null)
                    {
                        actions.Add(action);
                        break; // Chỉ áp dụng rule đầu tiên match
                    }
                }
            }
            
            return actions;
        }
    }
}

