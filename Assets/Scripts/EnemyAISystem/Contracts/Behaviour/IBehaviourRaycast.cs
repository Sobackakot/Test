using UnityEngine;

namespace Lucky38.EnemyAI.Contracts.Behaviour
{
    public interface IBehaviourRaycast : IBehaviourBase
    {
        bool RaycastForward(Vector3 targetPos);
    }
}