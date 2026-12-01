using Lucky38.Survival.Contracts.Config;

namespace Lucky38.Survival.Contracts.Agent
{
    public interface ISurvivalCommandGateway
    {
        void Start(SurvivalBalanceSnapshot balance);
        void Tick(float deltaSeconds);
        void Stop();
    }
}
