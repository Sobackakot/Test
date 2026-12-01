using Zenject;

namespace Lucky38.Combat.Domain.Condition
{
    internal sealed class CombatConditionFactory
    {
        private readonly DiContainer _container;

        public CombatConditionFactory(DiContainer container)
        {
            _container = container;
        }

        public ICombatCondition All(params ICombatCondition[] parts)
        {
            return _container.Instantiate<AllCondition>(new object[] { parts });
        }

        public ICombatCondition Not(ICombatCondition inner)
        {
            return _container.Instantiate<NotCondition>(new object[] { inner });
        }

        public ICombatCondition HasEnemy()
        {
            return _container.Instantiate<HasEnemyCondition>();
        }

        public ICombatCondition InRange()
        {
            return _container.Instantiate<InRangeCondition>();
        }

        public ICombatCondition CoolingDown()
        {
            return _container.Instantiate<CoolingDownCondition>();
        }

        public ICombatCondition Frozen()
        {
            return _container.Instantiate<FrozenCondition>();
        }

        public ICombatCondition EnemyDead()
        {
            return _container.Instantiate<EnemyDeadCondition>();
        }
    }
}
