using Lucky38.Survival.Contracts.Agent;

namespace Lucky38.Survival.Application.Session
{
    public sealed class TickContext
    {
        public float Delta;
        public ISurvivalSimulation Simulation;
        public SurvivalSessionState State;
    }
}
