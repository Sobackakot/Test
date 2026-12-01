using Lucky38.Combat.Contracts.Sense;

namespace Lucky38.Combat.Contracts.Agent
{
    public interface ICombatCommandGateway
    {
        void Start();
        void Stop();
        void Tick(CombatSenseSnapshot sense, ICombatActuator actuator);
    }
}
