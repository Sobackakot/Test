
namespace Lucky38.EnemyAI.Contracts.Planer
{
    public interface IPlaner<T> where T : IEntityContext
    {
        void SubscribeActions(T context);
        void UnsubscribeActions(T context);
        void UpdateContext(T context);
        void RegisterAction(IAction<T> action);
    } 
}
