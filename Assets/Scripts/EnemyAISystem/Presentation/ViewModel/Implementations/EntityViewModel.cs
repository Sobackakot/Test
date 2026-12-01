using Lucky38.EnemyAI.Contracts.View;
using Lucky38.UnitReact.Core;

namespace Lucky38.EnemyAI.Presentation.ViewModel
{
    internal sealed class EntityViewModel : IEntityViewModel
    {
        private readonly ReactiveProperty<bool> _isIdle = new(false);
        private readonly ReactiveProperty<bool> _isHasTarget = new(false);
        private readonly ReactiveProperty<bool> _isFollowTarget = new(false);
        private readonly ReactiveProperty<bool> _isLookTarget = new(false);
        private readonly ReactiveProperty<bool> _isAttackTarget = new(false);
        private readonly ReactiveProperty<bool> _isDead = new(false);

        public IReadOnlyReactiveProperty<bool> IsIdle => _isIdle;
        public IReadOnlyReactiveProperty<bool> IsHasTarget => _isHasTarget;
        public IReadOnlyReactiveProperty<bool> IsFollowTarget => _isFollowTarget;
        public IReadOnlyReactiveProperty<bool> IsLookTarget => _isLookTarget;
        public IReadOnlyReactiveProperty<bool> IsAttackTarget => _isAttackTarget;
        public IReadOnlyReactiveProperty<bool> IsDead => _isDead;

        public void SetIdle(bool value) => _isIdle.Value = value;
        public void SetHasTarget(bool value) => _isHasTarget.Value = value;
        public void SetFollowTarget(bool value) => _isFollowTarget.Value = value;
        public void SetLookTarget(bool value) => _isLookTarget.Value = value;
        public void SetAttackTarget(bool value) => _isAttackTarget.Value = value;
        public void SetDead(bool value) => _isDead.Value = value;

        public void Dispose()
        {
            _isIdle.Dispose();
            _isHasTarget.Dispose();
            _isFollowTarget.Dispose();
            _isLookTarget.Dispose();
            _isAttackTarget.Dispose();
            _isDead.Dispose();
        }
    }
}
