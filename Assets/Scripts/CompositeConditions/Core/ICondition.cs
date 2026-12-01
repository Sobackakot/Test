namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Контракт атомарного или составного условия, проверяемого на контексте TContext.
    /// </summary>
    public interface ICondition<in TContext>
    {
        bool IsSatisfied(TContext ctx);
    }
}
