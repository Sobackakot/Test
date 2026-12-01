using Lucky38.Survival.Contracts.Inventory;
using Lucky38.Survival.Domain.World;
using Zenject;

namespace Lucky38.Survival.Domain.Condition
{
    internal sealed class WorldConditionFactory
    {
        private readonly DiContainer _container;

        public WorldConditionFactory(DiContainer container)
        {
            _container = container;
        }

        public IWorldCondition All(params IWorldCondition[] parts)
        {
            return _container.Instantiate<AllCondition>(new object[] { parts });
        }

        public IWorldCondition Any(params IWorldCondition[] parts)
        {
            return _container.Instantiate<AnyCondition>(new object[] { parts });
        }

        public IWorldCondition Not(IWorldCondition inner)
        {
            return _container.Instantiate<NotCondition>(new object[] { inner });
        }

        public IWorldCondition HungerBelow(float threshold)
        {
            return _container.Instantiate<HungerBelowCondition>(new object[] { threshold });
        }

        public IWorldCondition ThirstBelow(float threshold)
        {
            return _container.Instantiate<ThirstBelowCondition>(new object[] { threshold });
        }

        public IWorldCondition EnergyBelow(float threshold)
        {
            return _container.Instantiate<EnergyBelowCondition>(new object[] { threshold });
        }

        public IWorldCondition RawAtLeast(int count)
        {
            return _container.Instantiate<RawFoodAtLeastCondition>(new object[] { count });
        }

        public IWorldCondition RawBelow(int count)
        {
            return _container.Instantiate<RawFoodBelowCondition>(new object[] { count });
        }

        public IWorldCondition CookedAtLeast(int count)
        {
            return _container.Instantiate<CookedFoodAtLeastCondition>(new object[] { count });
        }

        public IWorldCondition CookedBelow(int count)
        {
            return _container.Instantiate<CookedFoodBelowCondition>(new object[] { count });
        }

        public IWorldCondition ReserveAtLeast(int count)
        {
            return _container.Instantiate<ReserveAtLeastCondition>(new object[] { count });
        }

        public IWorldCondition ReserveBelow(int count)
        {
            return _container.Instantiate<ReserveBelowCondition>(new object[] { count });
        }

        public IWorldCondition WoodAtLeast(int count)
        {
            return _container.Instantiate<WoodAtLeastCondition>(new object[] { count });
        }

        public IWorldCondition WoodBelow(int count)
        {
            return _container.Instantiate<WoodBelowCondition>(new object[] { count });
        }

        public IWorldCondition WaterAtLeast(int count)
        {
            return _container.Instantiate<WaterAtLeastCondition>(new object[] { count });
        }

        public IWorldCondition WaterBelow(int count)
        {
            return _container.Instantiate<WaterBelowCondition>(new object[] { count });
        }

        public IWorldCondition AmmoBelow(int count)
        {
            return _container.Instantiate<AmmoBelowCondition>(new object[] { count });
        }

        public IWorldCondition HasItem(ItemKind kind)
        {
            return _container.Instantiate<HasItemCondition>(new object[] { kind });
        }

        public IWorldCondition FireLit()
        {
            return _container.Instantiate<FireLitCondition>();
        }
    }
}
