using Lucky38.Combat.Contracts.Action;
using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.Sense;
using UnityEngine;
using Zenject;

namespace Lucky38.Combat.Presentation.Actor
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Combat/Actor View")]
    public sealed class CombatActorView : MonoBehaviour, ICombatActuator
    {
        [SerializeField] private float _speed = 3.5f;
        [SerializeField] private float _range = 1.6f;
        [SerializeField] private float _damage = 34f;
        [SerializeField] private float _strikeCooldown = 0.75f;
        [SerializeField] private float _seekRadius = 25f;

        private ICombatCommandGateway _gateway;
        private CombatTargetRegistry _targets;
        private int _targetId;
        private float _cooldownLeft;
        private float _freezeLeft;
        private bool _started;

        [Inject]
        public void Construct(ICombatCommandGateway gateway, CombatTargetRegistry targets)
        {
            _gateway = gateway;
            _targets = targets;
        }

        public void Freeze(float seconds)
        {
            if (seconds > _freezeLeft) _freezeLeft = seconds;
        }

        private void Start()
        {
            if (_gateway == null) return;
            _gateway.Start();
            _started = true;
        }

        private void Update()
        {
            if (!_started || _gateway == null) return;
            float delta = Time.deltaTime;
            if (_cooldownLeft > 0f) _cooldownLeft -= delta;
            if (_freezeLeft > 0f) _freezeLeft -= delta;
            if (Input.GetKeyDown(KeyCode.F)) Freeze(1.5f);
            _gateway.Tick(ReadSense(), this);
        }

        private void OnDestroy()
        {
            if (_gateway == null) return;
            _gateway.Stop();
            _started = false;
        }

        public void Perform(CombatActionKind kind)
        {
            switch (kind)
            {
                case CombatActionKind.Seek:
                    Seek();
                    break;
                case CombatActionKind.Approach:
                    Approach();
                    break;
                case CombatActionKind.Strike:
                    Strike();
                    break;
                case CombatActionKind.Endure:
                    break;
            }
        }

        private CombatSenseSnapshot ReadSense()
        {
            CombatTarget target = CurrentTarget();
            bool alive = target != null && !target.Dead;
            bool inRange = alive && Distance(target) <= _range;
            return new CombatSenseSnapshot
            {
                HasEnemy = alive,
                EnemyDead = target != null && target.Dead,
                InRange = inRange,
                CoolingDown = _cooldownLeft > 0f,
                Frozen = _freezeLeft > 0f
            };
        }

        private void Seek()
        {
            CombatTarget current = CurrentTarget();
            if (current != null && !current.Dead) return;
            _targetId = _targets == null ? 0 : _targets.Closest(transform.position, _seekRadius, transform);
        }

        private void Approach()
        {
            CombatTarget target = CurrentTarget();
            if (target == null || target.Dead || _freezeLeft > 0f) return;
            transform.position = Vector3.MoveTowards(transform.position, target.transform.position, _speed * Time.deltaTime);
        }

        private void Strike()
        {
            CombatTarget target = CurrentTarget();
            if (target == null || target.Dead || _freezeLeft > 0f || _cooldownLeft > 0f) return;
            if (Distance(target) > _range) return;
            target.Hit(_damage);
            _cooldownLeft = _strikeCooldown;
        }

        private CombatTarget CurrentTarget()
        {
            if (_targets == null) _targets = CombatTargetRegistry.Shared;
            CombatTarget target;
            if (!_targets.TryGet(_targetId, out target)) _targetId = 0;
            return target;
        }

        private float Distance(CombatTarget mark)
        {
            return Vector3.Distance(transform.position, mark.transform.position);
        }
    }
}
