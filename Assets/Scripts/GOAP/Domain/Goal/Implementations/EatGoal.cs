using Lucky38.Survival.Contracts.Goal;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Condition;
using Lucky38.Survival.Domain.World;
using Zenject;

namespace Lucky38.Survival.Domain.Goal
{
    internal interface IEatEstimateRule
    {
        bool Applies(WorldState state);
        float Estimate(WorldState state);
    }

    internal sealed class ConditionEstimateRule : IEatEstimateRule
    {
        private readonly IWorldCondition _condition;
        private readonly float _estimate;

        public ConditionEstimateRule(IWorldCondition condition, float estimate)
        {
            _condition = condition;
            _estimate = estimate;
        }

        public bool Applies(WorldState state)
        {
            return _condition != null && _condition.IsMet(state);
        }

        public float Estimate(WorldState state)
        {
            return _estimate;
        }
    }

    internal sealed class EatEstimateChain
    {
        private readonly IEatEstimateRule[] _rules;

        public EatEstimateChain(DiContainer container, WorldConditionFactory conditions)
        {
            IWorldCondition canLight = conditions.Any(conditions.FireLit(), conditions.WoodAtLeast(1), conditions.HasItem(ItemKind.FireStarter));
            IWorldCondition cookware = conditions.HasItem(ItemKind.Cookware);
            IWorldCondition raw = conditions.RawAtLeast(1);
            _rules = new IEatEstimateRule[]
            {
                Rule(container, conditions.CookedAtLeast(1), 1f),
                Rule(container, conditions.All(raw, conditions.FireLit(), cookware), 4f),
                Rule(container, conditions.All(raw, canLight, cookware), 5f),
                Rule(container, conditions.All(cookware, canLight), 5.5f),
                Rule(container, conditions.All(conditions.Not(cookware), conditions.WoodAtLeast(2)), 7.5f),
                Rule(container, raw, 8f),
                Rule(container, conditions.ReserveAtLeast(1), 9f)
            };
        }

        private static IEatEstimateRule Rule(DiContainer container, IWorldCondition condition, float score)
        {
            return container.Instantiate<ConditionEstimateRule>(new object[] { condition, score });
        }

        public float Estimate(WorldState state)
        {
            for (int i = 0; i < _rules.Length; i++)
            {
                if (_rules[i].Applies(state)) return _rules[i].Estimate(state);
            }
            return 8.5f;
        }
    }

    internal sealed class EatGoal : IGoalLogic
    {
        private readonly EatEstimateChain _estimates;

        public EatGoal(EatEstimateChain estimates)
        {
            _estimates = estimates;
        }

        public GoalKind Kind => GoalKind.Eat;
        public string Name => "Утолить голод";
        public float BasePriority => 3f;

        public bool IsSatisfied(WorldState state, SurvivalBalance balance)
        {
            return state.Hunger <= balance.EatHungerThreshold;
        }

        public float DynamicBonus(WorldState state, SurvivalBalance balance)
        {
            float value = (state.Hunger - 30f) / 70f;
            if (value < 0f) value = 0f;
            if (value > 1f) value = 1f;
            return value * 2f;
        }

        public float Estimate(WorldState state, GoalDecision decision, SurvivalBalance balance)
        {
            if (state.Hunger <= balance.EatHungerThreshold) return 0f;
            return _estimates.Estimate(state);
        }
    }
}
