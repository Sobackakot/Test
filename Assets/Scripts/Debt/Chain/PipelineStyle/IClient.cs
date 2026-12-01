
namespace Lucky38.Debt.Chain
{
    public interface IClient
    {
        ServiceRequirements Requirements { get; set; }
        bool IsServiceComplete();
    } 
}

