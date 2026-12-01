namespace Lucky38.EnemyAI.Contracts.Behaviour
{
    public interface IBehaviourBase
    {
        void Enter();
        void Exit();
        void Update();
        void LateUpdate();
        void FixedUpdate();
    }
}