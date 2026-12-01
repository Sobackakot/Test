using System.Collections.Generic;

namespace Lucky38.EnemyAI.Contracts.Repository
{
    public interface ITargetSingleRepository : IRepository
    {
         List<ITargetable> activeTargets { get;  }

         void RegisterTarget(ITargetable target);
         void UnregisterTarget(ITargetable target);
         List<ITargetable> GetTargets();
    }
}