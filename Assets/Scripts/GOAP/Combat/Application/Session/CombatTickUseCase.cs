using System.Collections.Generic;
using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.Sense;

namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatTickUseCase : ICombatCommandGateway
    {
        private readonly ICombatSimulation _simulation;
        private readonly CombatSessionState _state;
        private readonly List<ICombatTickHandler> _handlers;

        public CombatTickUseCase(ICombatSimulation simulation, CombatSessionState state, List<ICombatTickHandler> handlers)
        {
            _simulation = simulation;
            _state = state;
            _handlers = handlers ?? new List<ICombatTickHandler>();
            _handlers.Sort((left, right) => left.Order.CompareTo(right.Order));
        }

        public void Start()
        {
            _state.ClearPlan();
            _state.GoalName = string.Empty;
            _state.Running = true;
        }

        public void Stop()
        {
            _state.Running = false;
            _state.ClearPlan();
        }

        public void Tick(CombatSenseSnapshot sense, ICombatActuator actuator)
        {
            if (_state == null || !_state.Running || _simulation == null) return;
            _simulation.ApplySense(sense);
            var context = new CombatTickContext
            {
                Simulation = _simulation,
                State = _state,
                Actuator = actuator
            };
            for (int i = 0; i < _handlers.Count; i++)
            {
                if (_handlers[i].TryHandle(context)) return;
            }
        }
    }
}
