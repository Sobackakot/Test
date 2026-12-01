using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class DrinkAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.Drink;
        public override string Name => "Пить";
        public override float Cost => 1f;
        public override float BaseDuration => 1f;
        public override float BaseFailChance => 0.02f;

        public DrinkAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.WaterAtLeast(1);
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Water -= 1;
            state.Thirst = 0f;
        }
    }
}
