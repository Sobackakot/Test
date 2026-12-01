using System.Collections.Generic;
using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Goal
{
    internal interface IGoalHandler
    {
        IGoalLogic Logic { get; }
        GoalDecision Evaluate(WorldState state, SurvivalBalance balance);
        bool IsSatisfied(WorldState state, GoalDecision decision, SurvivalBalance balance);
    }

    internal sealed class StandardGoalHandler : IGoalHandler
    {
        private readonly IGoalLogic _logic;

        public StandardGoalHandler(IGoalLogic logic)
        {
            _logic = logic;
        }

        public IGoalLogic Logic => _logic;

        public GoalDecision Evaluate(WorldState state, SurvivalBalance balance)
        {
            if (_logic.IsSatisfied(state, balance)) return null;
            float score = _logic.BasePriority + _logic.DynamicBonus(state, balance);
            return new GoalDecision
            {
                HasGoal = true,
                Kind = _logic.Kind,
                Name = _logic.Name,
                Priority = score,
                BatchTarget = 0
            };
        }

        public bool IsSatisfied(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            return _logic.IsSatisfied(state, balance);
        }
    }

    internal sealed class StockpileGoalHandler : IGoalHandler
    {
        private readonly StockpileGoal _logic;
        private readonly StockpilePolicy _policy;

        public StockpileGoalHandler(StockpileGoal logic, StockpilePolicy policy)
        {
            _logic = logic;
            _policy = policy;
        }

        public IGoalLogic Logic => _logic;

        public GoalDecision Evaluate(WorldState state, SurvivalBalance balance)
        {
            return _policy.Build(state, balance, _logic.BasePriority);
        }

        public bool IsSatisfied(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            if (decision == null) return true;
            return state.FoodReserve >= decision.BatchTarget;
        }
    }

    internal sealed class GoalProcessor : IGoalQuery
    {
        private readonly List<IGoalHandler> _handlers;
        private readonly Dictionary<GoalKind, IGoalHandler> _byKind;

        public GoalProcessor(List<IGoalHandler> handlers)
        {
            _handlers = handlers ?? new List<IGoalHandler>();
            _byKind = new Dictionary<GoalKind, IGoalHandler>();
            for (int i = 0; i < _handlers.Count; i++)
                _byKind[_handlers[i].Logic.Kind] = _handlers[i];
        }

        public GoalDecision Select(WorldState state, SurvivalBalance balance)
        {
            GoalDecision best = null;
            float bestScore = float.MinValue;
            for (int i = 0; i < _handlers.Count; i++)
            {
                GoalDecision candidate = _handlers[i].Evaluate(state, balance);
                if (candidate == null || !candidate.HasGoal) continue;
                if (candidate.Priority <= bestScore) continue;
                bestScore = candidate.Priority;
                best = candidate;
            }
            if (best != null) return best;
            return new GoalDecision { HasGoal = false, Name = string.Empty };
        }

        public bool IsSatisfied(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            if (decision == null || !decision.HasGoal) return true;
            IGoalHandler handler;
            if (!_byKind.TryGetValue(decision.Kind, out handler) || handler == null) return true;
            return handler.IsSatisfied(state, decision, balance);
        }

        public IGoalLogic Find(GoalKind kind)
        {
            IGoalHandler handler;
            if (!_byKind.TryGetValue(kind, out handler) || handler == null) return null;
            return handler.Logic;
        }
    }
}
