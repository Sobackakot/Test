using System;
using Lucky38.UnitReact.Core;

namespace Lucky38.EnemyAI.Contracts.View
{
    public interface IEntityViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<bool> IsIdle { get; }
        IReadOnlyReactiveProperty<bool> IsHasTarget { get; }
        IReadOnlyReactiveProperty<bool> IsFollowTarget { get; }
        IReadOnlyReactiveProperty<bool> IsLookTarget { get; }
        IReadOnlyReactiveProperty<bool> IsAttackTarget { get; }
        IReadOnlyReactiveProperty<bool> IsDead { get; }

        void SetIdle(bool value);
        void SetHasTarget(bool value);
        void SetFollowTarget(bool value);
        void SetLookTarget(bool value);
        void SetAttackTarget(bool value);
        void SetDead(bool value);
    }
}
