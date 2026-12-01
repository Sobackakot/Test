using System;

namespace Lucky38.Goap.Domain
{

public class HungerSensor : WorldFactSensor
{
    public HungerSensor(IAgentContext Context) : base(Context)
    {
    }

    public override GOAPFact SenseFact()
    {
        // ������ ������������ ������:
        if (Context.IsCharacterHungry())
        {
            return new IsHungryFact(true);
        }

        // ���� �� �������, ���������� null (���������� ����� = false)
        return null;
    }
}
}
