using System.Collections.Generic;
using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.Config;

namespace Lucky38.Survival.Application.Session
{
    public sealed class SurvivalTickUseCase : ISurvivalCommandGateway
    {
        private readonly ISurvivalSimulation _simulation;
        private readonly SurvivalSessionState _state;
        private readonly SurvivalEventLog _log;
        private readonly List<ITickHandler> _handlers;
        private readonly float _maxDelta = 0.25f;

        public SurvivalTickUseCase(
            ISurvivalSimulation simulation,
            SurvivalSessionState state,
            SurvivalEventLog log,
            List<ITickHandler> handlers)
        {
            _simulation = simulation;
            _state = state;
            _log = log;
            _handlers = handlers ?? new List<ITickHandler>();
            _handlers.Sort((left, right) => left.Order.CompareTo(right.Order));
        }

        public void Start(SurvivalBalanceSnapshot balance)
        {
            _state.ClearRun();
            _log.Clear();
            _simulation.Reset(balance);
            _state.Running = true;
        }

        public void Stop()
        {
            _state.Running = false;
            _state.Busy = false;
        }

        public void Tick(float deltaSeconds)
        {
            if (!_state.Running || deltaSeconds <= 0f) return;
            if (deltaSeconds > _maxDelta) deltaSeconds = _maxDelta;
            if (_state.ReplanCooldown > 0f) _state.ReplanCooldown -= deltaSeconds;
            var context = new TickContext
            {
                Delta = deltaSeconds,
                Simulation = _simulation,
                State = _state
            };
            for (int i = 0; i < _handlers.Count; i++)
            {
                if (_handlers[i].TryHandle(context)) return;
            }
        }
    }
}
