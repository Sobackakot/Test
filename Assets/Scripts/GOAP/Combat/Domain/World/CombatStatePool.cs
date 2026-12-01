using Lucky38.UnitReact.Pool;
using Zenject;

namespace Lucky38.Combat.Domain.World
{
    internal sealed class CombatStatePool : PoolObjectClass<CombatState>
    {
        private readonly DiContainer _container;

        public CombatStatePool(DiContainer container)
        {
            _container = container;
        }

        public CombatState RentCopy(CombatState source)
        {
            CombatState copy = Rent() ?? _container.Instantiate<CombatState>();
            if (source == null) return copy;
            copy.HasEnemy = source.HasEnemy;
            copy.InRange = source.InRange;
            copy.CoolingDown = source.CoolingDown;
            copy.Frozen = source.Frozen;
            copy.EnemyDead = source.EnemyDead;
            return copy;
        }

        public void Return(CombatState state)
        {
            if (state == null) return;
            TryRelease(state);
        }
    }
}
