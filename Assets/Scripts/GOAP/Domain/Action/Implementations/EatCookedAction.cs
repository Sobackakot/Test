using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.Condition;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class EatCookedAction : SurvivalActionBase
    {
        public EatCookedAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.CookedAtLeast(1);
        }

        public override ActionKind Kind => ActionKind.EatCooked;
        public override string Name => "Съесть готовое";
        public override float Cost => 1f;
        public override float BaseDuration => 1f;
        public override float BaseFailChance => 0.05f;

        public override void ApplyEffects(WorldState state)
        {
            state.CookedFood -= 1;
            state.Hunger = 0f;
            if (state.Energy < 70f) state.Energy = 70f;
        }
    }
}
