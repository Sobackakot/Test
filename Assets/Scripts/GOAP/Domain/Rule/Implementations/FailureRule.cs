using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Contracts.Random;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Rule
{
    internal sealed class FailureRule
    {
        private readonly IRandomSource _random;
        private readonly ActionMath _math;

        public FailureRule(IRandomSource random, ActionMath math)
        {
            _random = random;
            _math = math;
        }

        public void Apply(WorldState state, ItemKind[] tools, SurvivalBalance balance)
        {
            state.Energy -= balance.FailureEnergyLoss;
            if (state.Energy < 0f) state.Energy = 0f;
            if (tools == null || tools.Length == 0) return;
            ItemModel tool = state.Inventory.GetBest(tools);
            if (tool == null) return;
            if (_random.NextFloat() >= _math.BreakChance(tool.Quality)) return;
            tool.Durability = 0f;
            state.Inventory.RemoveBroken();
        }
    }
}
