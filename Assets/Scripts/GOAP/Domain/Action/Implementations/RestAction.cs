using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class RestAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.Rest;
        public override string Name => "Отдых";
        public override float Cost => 1f;
        public override float BaseDuration => 6f;
        public override float BaseFailChance => 0.02f;

        public RestAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.EnergyBelow(70f),
                conditions.HungerBelow(95f),
                conditions.ThirstBelow(95f));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Energy = 100f;
        }
    }
}
