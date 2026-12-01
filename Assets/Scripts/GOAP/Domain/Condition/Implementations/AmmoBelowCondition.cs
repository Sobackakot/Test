using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class AmmoBelowCondition : IWorldCondition
    {
        private readonly int _limit;

        public AmmoBelowCondition(int limit)
        {
            _limit = limit;
        }

        public bool IsMet(WorldState state)
        {
            if (state.Inventory == null) return true;
            int ammo = state.Inventory.Count(ItemKind.SelfMadeArrow) + state.Inventory.Count(ItemKind.Bolt);
            return ammo < _limit;
        }
    }
}
