using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class CraftAmmoAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.CraftAmmo;
        public override string Name => "Сделать стрелы";
        public override float Cost => 1.5f;
        public override float BaseDuration => 3f;
        public override float BaseFailChance => 0.05f;

        private readonly Inventory.ItemPool _items;

        public CraftAmmoAction(Condition.WorldConditionFactory conditions, Inventory.ItemPool items)
        {
            _items = items;
            Preconditions = conditions.All(conditions.WoodAtLeast(1), conditions.AmmoBelow(4));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Wood -= 1;
            state.Inventory.Add(_items.RentNew(ItemKind.SelfMadeArrow, 90f, 100f));
        }
    }
}
