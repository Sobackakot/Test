using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.Sense;

namespace Lucky38.Combat.Application.Session
{
    public sealed class CombatTickContext
    {
        public ICombatSimulation Simulation;
        public CombatSessionState State;
        public ICombatActuator Actuator;
    }
}
