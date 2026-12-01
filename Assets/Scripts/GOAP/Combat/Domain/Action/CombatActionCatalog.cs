using System.Collections.Generic;
using Lucky38.Combat.Contracts.Action;

namespace Lucky38.Combat.Domain.Action
{
    internal sealed class CombatActionCatalog
    {
        private readonly List<ICombatAction> _all;
        private readonly Dictionary<CombatActionKind, ICombatAction> _byKind;

        public CombatActionCatalog(List<ICombatAction> actions)
        {
            _all = actions ?? new List<ICombatAction>();
            _byKind = new Dictionary<CombatActionKind, ICombatAction>();
            for (int i = 0; i < _all.Count; i++)
                _byKind[_all[i].Kind] = _all[i];
        }

        public IReadOnlyList<ICombatAction> All => _all;

        public ICombatAction Find(CombatActionKind kind)
        {
            ICombatAction action;
            if (!_byKind.TryGetValue(kind, out action)) return null;
            return action;
        }
    }
}
