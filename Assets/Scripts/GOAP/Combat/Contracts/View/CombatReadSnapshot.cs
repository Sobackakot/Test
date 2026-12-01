namespace Lucky38.Combat.Contracts.View
{
    public sealed class CombatReadSnapshot
    {
        public bool Running;
        public string GoalName;
        public string ActionName;
        public string PlanText;
        public bool HasEnemy;
        public bool InRange;
        public bool CoolingDown;
        public bool Frozen;
        public bool EnemyDead;
    }
}
