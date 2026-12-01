using Lucky38.Survival.Domain.Inventory;
using Lucky38.UnitReact.Pool;
using Zenject;

namespace Lucky38.Survival.Domain.World
{
    internal sealed class WorldPool : PoolObjectClass<WorldState>
    {
        private readonly DiContainer _container;
        private readonly ItemPool _items;

        public WorldPool(DiContainer container, ItemPool items)
        {
            _container = container;
            _items = items;
        }

        public WorldState RentCopy(WorldState source)
        {
            WorldState copy = RentState();
            if (source == null) return copy;
            copy.CopyFrom(source, _items);
            copy.Revision = source.Revision;
            return copy;
        }

        public WorldState RentState()
        {
            WorldState state = Rent();
            if (state == null) state = _container.Instantiate<WorldState>();
            state.Inventory.Attach(_items);
            return state;
        }

        public void Return(WorldState state)
        {
            if (state == null) return;
            if (state.Inventory != null) state.Inventory.ReleaseAll();
            TryRelease(state);
        }
    }
}
