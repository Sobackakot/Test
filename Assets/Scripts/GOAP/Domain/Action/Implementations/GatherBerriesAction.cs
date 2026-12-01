using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class GatherBerriesAction : SurvivalActionBase
    {
        public GatherBerriesAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.RawBelow(6);
        }

        public override ActionKind Kind => ActionKind.GatherBerries;
        public override string Name => "Собрать ягоды";
        public override float Cost => 0.5f;
        public override float BaseDuration => 4f;
        public override float BaseFailChance => 0.08f;

        public override void ApplyEffects(WorldState state)
        {
            state.RawFood += 1;
        }
    }
}
