using Lucky38.Combat.Contracts.Sense;

namespace Lucky38.Combat.Domain.World
{
    internal sealed class CombatState
    {
        public bool HasEnemy;
        public bool InRange;
        public bool CoolingDown;
        public bool Frozen;
        public bool EnemyDead;

        public void ApplySense(CombatSenseSnapshot sense)
        {
            HasEnemy = sense.HasEnemy;
            InRange = sense.InRange;
            CoolingDown = sense.CoolingDown;
            Frozen = sense.Frozen;
            EnemyDead = sense.EnemyDead;
        }

        public CombatSenseSnapshot ToSense()
        {
            return new CombatSenseSnapshot
            {
                HasEnemy = HasEnemy,
                InRange = InRange,
                CoolingDown = CoolingDown,
                Frozen = Frozen,
                EnemyDead = EnemyDead
            };
        }

        public CombatState Clone()
        {
            return new CombatState
            {
                HasEnemy = HasEnemy,
                InRange = InRange,
                CoolingDown = CoolingDown,
                Frozen = Frozen,
                EnemyDead = EnemyDead
            };
        }

        public int Signature()
        {
            int value = 0;
            if (HasEnemy) value |= 1;
            if (InRange) value |= 2;
            if (CoolingDown) value |= 4;
            if (Frozen) value |= 8;
            if (EnemyDead) value |= 16;
            return value;
        }
    }
}
