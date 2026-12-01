

namespace Lucky38.EnemyAI.Contracts.State
{ 
    public interface IStateGame
    { 
        void EnterState();
        void ExitState();
        void UpdateState();
        void LateUpdateState();
        void FixedUpdateState();
    }
}


