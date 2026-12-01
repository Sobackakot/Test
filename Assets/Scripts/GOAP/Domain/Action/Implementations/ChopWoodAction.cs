using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class ChopWoodAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.ChopWood;
        public override string Name => "Рубить дрова";
        public override float Cost => 1f;
        public override float BaseDuration => 3f;
        public override float BaseFailChance => 0.08f;
        public override ItemKind[] RequiredTools => new[] { ItemKind.FoundAxe, ItemKind.SelfMadeAxe };

        public ChopWoodAction(Condition.WorldConditionFactory conditions)
        {
            Preconditions = conditions.All(
                conditions.WoodBelow(12),
                conditions.Any(conditions.HasItem(ItemKind.FoundAxe), conditions.HasItem(ItemKind.SelfMadeAxe)));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Wood += 5;
        }
    }
}
