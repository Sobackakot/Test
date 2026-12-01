
namespace Lucky38.EnemyAI.Contracts.Entity
{
    public interface IEntityCommon
    {
        void InitializeEntityAI(

            IRepositorySubject entityRepository,
            IEntityContext context,  
            IBehaviourHandler behaviourHandler,
            IStateMachine stateMachine,
            IPlaner<IEntityContext> planer);

        void Initializable();
        void Disposable();
        void Tick();
        void LateTick();
        void FixedTick();
    }
}