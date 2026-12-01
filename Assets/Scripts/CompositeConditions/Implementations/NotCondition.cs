using System;

namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Логическое отрицание (NOT) для оборачиваемого условия.
    /// </summary>
    public sealed class NotCondition<TContext> : ICondition<TContext>
    {
        public NotCondition(ICondition<TContext> internalCondition)
        {
            _internalCondition = internalCondition ?? throw new ArgumentNullException(nameof(internalCondition));
        }

        private readonly ICondition<TContext> _internalCondition;

        public bool IsSatisfied(TContext ctx)
        {
            return !_internalCondition.IsSatisfied(ctx);
        }
    }
}
