using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class CraftBowAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.CraftBow;
        public override string Name => "Смастерить лук";
        public override float Cost => 2f;
        public override float BaseDuration => 8f;
        public override float BaseFailChance => 0.12f;

        private readonly Inventory.ItemPool _items;

        public CraftBowAction(Condition.WorldConditionFactory conditions, Inventory.ItemPool items)
        {
            _items = items;
            Preconditions = conditions.All(conditions.WoodAtLeast(3), conditions.Not(conditions.HasItem(ItemKind.SelfMadeBow)));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Wood -= 3;
            state.Inventory.Add(_items.RentNew(ItemKind.SelfMadeBow, 75f, 100f));
        }
    }
}
