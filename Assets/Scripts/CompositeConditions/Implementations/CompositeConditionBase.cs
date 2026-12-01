using System;
using System.Collections.Generic;

namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Базовый класс для составных логических условий над списком дочерних ICondition.
    /// </summary>
    public abstract class CompositeConditionBase<TContext> : ICondition<TContext>
    {
        protected CompositeConditionBase(IReadOnlyList<ICondition<TContext>> conditions)
        {
            _conditions = conditions ?? throw new ArgumentNullException(nameof(conditions));
        }

        protected readonly IReadOnlyList<ICondition<TContext>> _conditions;

        public abstract bool IsSatisfied(TContext ctx);
    }
}
