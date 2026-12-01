using System.Collections.Generic;

namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Логическое И (AND) над набором условий с коротким замыканием без аллокаций.
    /// </summary>
    internal sealed class AndCondition<TContext> : CompositeConditionBase<TContext>
    {
        public AndCondition(IReadOnlyList<ICondition<TContext>> conditions) : base(conditions)
        {
        }

        public override bool IsSatisfied(TContext ctx)
        {
            for (int i = 0; i < _conditions.Count; i++)
            {
                if (!_conditions[i].IsSatisfied(ctx))
                    return false;
            }

            return true;
        }
    }
}
