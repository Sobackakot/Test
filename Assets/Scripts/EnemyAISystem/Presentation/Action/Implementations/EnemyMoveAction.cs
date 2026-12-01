
namespace Lucky38.EnemyAI.Presentation.Action
{

public class EnemyMoveAction : IAction<IEntityContext>
{
    public EnemyMoveAction(IEntity entity)
    {
        this.entity = entity;
    }

    public IEntity entity { get ; private set; }

    public void Subscribe(IEntityContext context)
    {
        context.OnExecuteMoveAction += entity.stateMachine.TryTransition;
    }

    public void Unsubscribe(IEntityContext context)
    {
        context.OnExecuteMoveAction -= entity.stateMachine.TryTransition;
    }
    public void Execute(IEntityContext context)
    {
        context.UpdateContext();
    }
}
}
