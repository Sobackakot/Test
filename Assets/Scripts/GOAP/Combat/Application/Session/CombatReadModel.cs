using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.Sense;
using Lucky38.Combat.Contracts.View;

namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatReadModel : ICombatRead
    {
        private readonly ICombatSimulation _simulation;
        private readonly CombatSessionState _state;

        public CombatReadModel(ICombatSimulation simulation, CombatSessionState state)
        {
            _simulation = simulation;
            _state = state;
        }

        public CombatReadSnapshot Capture()
        {
            CombatSenseSnapshot sense = _simulation != null ? _simulation.Capture() : new CombatSenseSnapshot();
            return new CombatReadSnapshot
            {
                Running = _state != null && _state.Running,
                GoalName = _state != null ? _state.GoalName : string.Empty,
                ActionName = _state != null ? _state.ActionName : string.Empty,
                PlanText = _state != null ? _state.PlanText() : string.Empty,
                HasEnemy = sense.HasEnemy,
                InRange = sense.InRange,
                CoolingDown = sense.CoolingDown,
                Frozen = sense.Frozen,
                EnemyDead = sense.EnemyDead
            };
        }
    }
}
