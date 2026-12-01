using System.Collections.Generic;
using UnityEngine;

namespace Lucky38.Combat.Presentation.Actor
{
    public sealed class CombatTargetRegistry
    {
        public static readonly CombatTargetRegistry Shared = new CombatTargetRegistry();

        private readonly Dictionary<int, CombatTarget> _byId = new Dictionary<int, CombatTarget>();
        private int _nextId;

        public int Register(CombatTarget target)
        {
            if (target == null) return 0;
            int id = ++_nextId;
            _byId[id] = target;
            return id;
        }

        public void Unregister(int id)
        {
            if (id == 0) return;
            _byId.Remove(id);
        }

        public bool TryGet(int id, out CombatTarget target)
        {
            if (id == 0) 
            {
                target = null;
                return false;
            }
            return _byId.TryGetValue(id, out target) && target != null;
        }

        public int Closest(Vector3 position, float radius, Transform self)
        {
            int bestId = 0;
            float bestDistance = radius;
            foreach (KeyValuePair<int, CombatTarget> pair in _byId)
            {
                CombatTarget mark = pair.Value;
                if (mark == null || mark.Dead) continue;
                if (self != null && (mark.transform == self || mark.transform.IsChildOf(self))) continue;
                float distance = Vector3.Distance(position, mark.transform.position);
                if (distance > bestDistance) continue;
                bestDistance = distance;
                bestId = pair.Key;
            }
            return bestId;
        }
    }
}
