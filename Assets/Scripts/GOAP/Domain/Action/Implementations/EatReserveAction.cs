using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class EatReserveAction : SurvivalActionBase
    {
        public EatReserveAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.ReserveAtLeast(1);
        }

        public override ActionKind Kind => ActionKind.EatReserve;
        public override string Name => "Съесть из запаса";
        public override float Cost => 9f;
        public override float BaseDuration => 1f;
        public override float BaseFailChance => 0.05f;

        public override void ApplyEffects(WorldState state)
        {
            state.FoodReserve -= 1;
            state.Hunger = 12f;
            if (state.Energy < 55f) state.Energy = 55f;
        }
    }
}
