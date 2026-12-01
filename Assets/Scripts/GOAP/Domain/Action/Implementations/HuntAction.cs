using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class HuntAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.Hunt;
        public override string Name => "Охота";
        public override float Cost => 0.8f;
        public override float BaseDuration => 10f;
        public override float BaseFailChance => 0.3f;
        public override ItemKind[] RequiredTools => new[] { ItemKind.SelfMadeBow, ItemKind.Crossbow };

        public HuntAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.RawBelow(6),
                conditions.Any(conditions.HasItem(ItemKind.SelfMadeBow), conditions.HasItem(ItemKind.Crossbow)),
                conditions.Any(conditions.HasItem(ItemKind.SelfMadeArrow), conditions.HasItem(ItemKind.Bolt)));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.RawFood += 2;
            if (!state.Inventory.RemoveOne(ItemKind.SelfMadeArrow))
                state.Inventory.RemoveOne(ItemKind.Bolt);
        }
    }
}
