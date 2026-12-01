using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class GatherWaterAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.GatherWater;
        public override string Name => "Набрать воду";
        public override float Cost => 0.4f;
        public override float BaseDuration => 3f;
        public override float BaseFailChance => 0.05f;

        public GatherWaterAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.WaterBelow(4);
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Water += 1;
        }
    }
}
