using Lucky38.Survival.Contracts.Agent;
using Zenject;

namespace Lucky38.Survival.Application.Session
{
    public sealed class SurvivalSessionBinder : IInitializable
    {
        private readonly ISurvivalSimulation _simulation;
        private readonly SurvivalEventLog _log;

        public SurvivalSessionBinder(ISurvivalSimulation simulation, SurvivalEventLog log)
        {
            _simulation = simulation;
            _log = log;
        }

        public void Initialize()
        {
            _simulation.Subscribe(_log);
        }
    }
}
