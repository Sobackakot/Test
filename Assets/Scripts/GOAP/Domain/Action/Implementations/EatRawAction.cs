using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class EatRawAction : SurvivalActionBase
    {
        public EatRawAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.RawAtLeast(1);
        }

        public override ActionKind Kind => ActionKind.EatRaw;
        public override string Name => "Съесть сырое";
        public override float Cost => 8f;
        public override float BaseDuration => 1.5f;
        public override float BaseFailChance => 0.2f;

        public override void ApplyEffects(WorldState state)
        {
            state.RawFood -= 1;
            state.Hunger = 18f;
            state.Energy = ClampVital(state.Energy + 30f);
        }
    }
}
