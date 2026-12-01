
namespace Lucky38.EnemyAI.Contracts.Entity
{
    public interface IEntity: IEntityCommon
    {
        ITargetSingleRepository repTarSingl { get; }
        ITargetTransientRepository repTarTrans { get; }
        IEntityContext context { get; }

        IEntityComponent components { get; }

        IEntityConfig config { get; }

        IBehaviourHandler behaviourHandler { get; }

        IStateMachine stateMachine { get; }

        IPlaner<IEntityContext> planer { get; }

        IRepositorySubject repositorySubject { get; }
        IEntityViewModel ViewModel { get; }
        void BindViewModel(IEntityViewModel viewModel);

    }
}

