
using System.Collections.Generic;

namespace Lucky38.EnemyAI.Presentation.State
{
    public abstract class EnemyStateBase : IStateGame
    {
        public EnemyStateBase(IEntity entity)
        {
            this.enemy = entity;
        }
        private protected List<IBehaviourBase> behaviours = new();
        private protected readonly IEntity enemy;
        public abstract void EnterState();
        public abstract void ExitState();
        public abstract void UpdateState();

        public abstract void LateUpdateState();
        public abstract void FixedUpdateState();
    }
     
}


