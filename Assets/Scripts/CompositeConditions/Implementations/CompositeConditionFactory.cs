namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Прямая фабрика создания составных условий And, Or и Not без рефлексии.
    /// </summary>
    public sealed class CompositeConditionFactory : ICompositeConditionFactory
    {
        public ICondition<TContext> CreateAnd<TContext>(params ICondition<TContext>[] conditions)
        {
            return new AndCondition<TContext>(conditions);
        }

        public ICondition<TContext> CreateOr<TContext>(params ICondition<TContext>[] conditions)
        {
            return new OrCondition<TContext>(conditions);
        }

        public ICondition<TContext> CreateNot<TContext>(ICondition<TContext> condition)
        {
            return new NotCondition<TContext>(condition);
        }
    }
}
