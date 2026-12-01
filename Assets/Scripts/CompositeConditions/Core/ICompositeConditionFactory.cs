namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Фабрика построения логических комбинаторов условий (And, Or, Not).
    /// </summary>
    public interface ICompositeConditionFactory
    {
        ICondition<TContext> CreateAnd<TContext>(params ICondition<TContext>[] conditions);

        ICondition<TContext> CreateOr<TContext>(params ICondition<TContext>[] conditions);

        ICondition<TContext> CreateNot<TContext>(ICondition<TContext> condition);
    }
}
