namespace Lucky38.Combat.Application.Session
{
    public interface ICombatTickHandler
    {
        int Order { get; }
        bool TryHandle(CombatTickContext context);
    }
}
