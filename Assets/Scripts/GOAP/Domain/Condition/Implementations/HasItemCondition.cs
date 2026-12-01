using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class HasItemCondition : IWorldCondition
    {
        private readonly ItemKind _kind;

        public HasItemCondition(ItemKind kind)
        {
            _kind = kind;
        }

        public bool IsMet(WorldState state)
        {
            return state.Inventory != null && state.Inventory.Has(_kind);
        }
    }
}
