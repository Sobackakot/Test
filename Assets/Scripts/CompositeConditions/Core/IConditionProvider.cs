namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Провайдер типизированных условий для контекста TContext.
    /// </summary>
    public interface IConditionProvider<TContext>
    {
        ICondition<TContext> Get<TCondition>() where TCondition : ICondition<TContext>;
    }
}
