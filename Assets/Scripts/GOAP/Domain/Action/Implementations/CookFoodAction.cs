using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class CookFoodAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.Cook;
        public override string Name => "Готовить";
        public override float Cost => 3f;
        public override float BaseDuration => 6f;
        public override float BaseFailChance => 0.15f;
        public override ItemKind[] RequiredTools => new[] { ItemKind.Cookware };

        public CookFoodAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.RawAtLeast(1),
                conditions.CookedBelow(6),
                conditions.FireLit(),
                conditions.HasItem(ItemKind.Cookware));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.RawFood -= 1;
            state.CookedFood += 1;
        }
    }
}
