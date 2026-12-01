namespace Lucky38.Survival.Domain.World
{
    internal sealed class SurvivalSession
    {
        public SurvivalAggregate Aggregate { get; }

        public SurvivalSession(SurvivalAggregate aggregate)
        {
            Aggregate = aggregate;
        }
        public SurvivalBalance Balance { get; set; }
    }
}
