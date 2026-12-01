namespace Lucky38.Survival.Contracts.Config
{
    public interface ISurvivalBalanceProvider
    {
        SurvivalBalanceSnapshot Capture();
    }
}
