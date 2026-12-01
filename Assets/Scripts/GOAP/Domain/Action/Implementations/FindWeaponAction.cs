using Lucky38.Survival.Contracts.Action;
using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class FindWeaponAction : SurvivalActionBase
    {
        public override ActionKind Kind => ActionKind.FindWeapon;
        public override string Name => "Найти оружие";
        public override float Cost => 4f;
        public override float BaseDuration => 8f;
        public override float BaseFailChance => 0.25f;

        private readonly Inventory.ItemPool _items;

        public FindWeaponAction(Condition.WorldConditionFactory conditions, Inventory.ItemPool items)
        {
            _items = items;
            Preconditions = conditions.All(
                conditions.Not(conditions.HasItem(ItemKind.SelfMadeBow)),
                conditions.Not(conditions.HasItem(ItemKind.Crossbow)));
        }

        public override void ApplyEffects(WorldState state)
        {
            state.Inventory.Add(_items.RentNew(ItemKind.Crossbow, 60f, 100f));
        }
    }
}
