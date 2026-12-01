using System.Collections.Generic;
using Lucky38.Combat.Contracts.Goal;
using Lucky38.Combat.Domain.World;

namespace Lucky38.Combat.Domain.Goal
{
    internal sealed class CombatGoalProcessor
    {
        private readonly List<ICombatGoalHandler> _handlers;

        public CombatGoalProcessor(List<ICombatGoalHandler> handlers)
        {
            _handlers = handlers ?? new List<ICombatGoalHandler>();
        }

        public CombatGoalDecision Select(CombatState state)
        {
            CombatGoalDecision best = null;
            float bestScore = float.MinValue;
            for (int i = 0; i < _handlers.Count; i++)
            {
                CombatGoalDecision candidate = _handlers[i].Evaluate(state);
                if (candidate == null || !candidate.HasGoal) continue;
                if (candidate.Priority <= bestScore) continue;
                bestScore = candidate.Priority;
                best = candidate;
            }
            if (best != null) return best;
            return new CombatGoalDecision { HasGoal = false, Name = string.Empty };
        }

        public bool IsAchieved(CombatState state, CombatGoalDecision decision)
        {
            ICombatGoalHandler handler = Find(decision);
            return handler == null || handler.IsAchieved(state);
        }

        public float Estimate(CombatState state, CombatGoalDecision decision)
        {
            ICombatGoalHandler handler = Find(decision);
            return handler == null ? 0f : handler.Estimate(state);
        }

        private ICombatGoalHandler Find(CombatGoalDecision decision)
        {
            if (decision == null || !decision.HasGoal) return null;
            for (int i = 0; i < _handlers.Count; i++)
            {
                if (_handlers[i].Kind == decision.Kind) return _handlers[i];
            }
            return null;
        }
    }
}
