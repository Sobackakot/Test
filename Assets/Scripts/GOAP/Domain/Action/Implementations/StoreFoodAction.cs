using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class StoreFoodAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.StoreFood;
        public override string Name => "Запасти еду";
        public override float Cost => 1f;
        public override float BaseDuration => 2f;
        public override float BaseFailChance => 0.05f;

        public StoreFoodAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.ReserveBelow(30),
                conditions.Any(conditions.CookedAtLeast(1), conditions.RawAtLeast(1)));
        }

        public override void ApplyEffects(WorldState state)
        {
            if (state.CookedFood >= 1) state.CookedFood -= 1;
            else state.RawFood -= 1;
            state.FoodReserve += 1;
        }
    }
}
