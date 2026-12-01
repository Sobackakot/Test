using UnityEngine;

namespace Lucky38.Combat.Presentation.Actor
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Combat/Target")]
    public sealed class CombatTarget : MonoBehaviour
    {
        [SerializeField] private float _health = 100f;

        private int _id;

        public int Id => _id;
        public float Health => _health;
        public bool Dead => _health <= 0f;

        private void OnEnable()
        {
            _id = CombatTargetRegistry.Shared.Register(this);
        }

        private void OnDisable()
        {
            CombatTargetRegistry.Shared.Unregister(_id);
            _id = 0;
        }

        public void Hit(float damage)
        {
            if (damage <= 0f || Dead) return;
            _health -= damage;
            if (_health < 0f) _health = 0f;
        }
    }
}
