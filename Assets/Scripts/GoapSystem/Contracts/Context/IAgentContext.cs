namespace Lucky38.Goap.Contracts
{
    public interface IAgentContext
    {
        float CurrentHunger { get; set; }
        float CurrentEnergy { get; set; }
        bool HasRawFood { get; set; }
        bool HasAxeTool { get; set; }
        bool HasWood { get; set; }
        bool IsFireLit { get; set; }
        float Now { get; }
        bool IsCharacterHungry();
    }
}
