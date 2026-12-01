
namespace Lucky38.EnemyAI.Contracts.Action
{
    public interface IAction<in T> where T : IEntityContext
    {
        void Subscribe(T context);
        void Unsubscribe(T context);
        void Execute(T context);
    }
}

