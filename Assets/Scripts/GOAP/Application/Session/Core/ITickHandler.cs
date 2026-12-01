namespace Lucky38.Survival.Application.Session
{
    public interface ITickHandler
    {
        int Order { get; }
        bool TryHandle(TickContext context);
    }
}
