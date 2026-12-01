using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class MakeCookwareAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.MakeCookware;
        public override string Name => "Сделать посуду";
        public override float Cost => 2f;
        public override float BaseDuration => 5f;
        public override float BaseFailChance => 0.1f;

        private readonly Inventory.ItemPool _items;

        public MakeCookwareAction(Condition.WorldConditionFactory conditions, Inventory.ItemPool items)
        {
            _items = items;
            Preconditions = conditions.All(conditions.WoodAtLeast(2), conditions.Not(conditions.HasItem(ItemKind.Cookware)));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Wood -= 2;
            state.Inventory.Add(_items.RentNew(ItemKind.Cookware, 80f, 100f));
        }
    }
}
