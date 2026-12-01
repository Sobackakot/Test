using Lucky38.Survival.Contracts.Inventory;
using Lucky38.UnitReact.Pool;
using Zenject;

namespace Lucky38.Survival.Domain.Inventory
{
    internal sealed class ItemPool : PoolObjectClass<ItemModel>
    {
        private readonly DiContainer _container;

        public ItemPool(DiContainer container)
        {
            _container = container;
        }

        public ItemModel RentLike(ItemModel source)
        {
            if (source == null) return null;
            ItemModel item = Rent();
            if (item == null) item = _container.Instantiate<ItemModel>(new object[] { source.Kind, source.Quality, source.Durability });
            else item.CopyFrom(source);
            return item;
        }

        public ItemModel RentNew(ItemKind kind, float quality, float durability)
        {
            ItemModel item = Rent();
            if (item == null) return _container.Instantiate<ItemModel>(new object[] { kind, quality, durability });
            item.Set(kind, quality, durability);
            return item;
        }

        public void Return(ItemModel item)
        {
            if (item == null) return;
            TryRelease(item);
        }
    }
}
