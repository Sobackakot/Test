using System.Collections.Generic;
using Lucky38.Survival.Contracts.Action;

namespace Lucky38.Survival.Domain.Action
{
    internal sealed class ActionCatalog
    {
        private readonly List<IActionLogic> _all;
        private readonly Dictionary<ActionKind, IActionLogic> _byKind;

        public ActionCatalog(List<IActionLogic> actions)
        {
            _all = actions ?? new List<IActionLogic>();
            _byKind = new Dictionary<ActionKind, IActionLogic>(_all.Count);
            for (int i = 0; i < _all.Count; i++) _byKind.Add(_all[i].Kind, _all[i]);
        }

        public IReadOnlyList<IActionLogic> All => _all;

        public IActionLogic Find(ActionKind kind)
        {
            IActionLogic logic;
            return _byKind.TryGetValue(kind, out logic) ? logic : null;
        }
    }
}
