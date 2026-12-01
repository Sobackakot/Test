using System.Collections.Generic;

namespace Lucky38.CompositeConditions
{
    /// <summary>
    /// Логическое ИЛИ (OR) над набором условий с коротким замыканием без аллокаций.
    /// </summary>
    internal sealed class OrCondition<TContext> : CompositeConditionBase<TContext>
    {
        public OrCondition(IReadOnlyList<ICondition<TContext>> conditions) : base(conditions)
        {
        }

        public override bool IsSatisfied(TContext ctx)
        {
            for (int i = 0; i < _conditions.Count; i++)
            {
                if (_conditions[i].IsSatisfied(ctx))
                    return true;
            }

            return false;
        }
    }
}
