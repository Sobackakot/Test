using System.Collections.Generic;
using System;

namespace Lucky38.Goap.Domain
{

// WorldFactSensor: ������� ����� ��� ���� "��������" ��������� ����.
public abstract class WorldFactSensor  
{
    public WorldFactSensor(IAgentContext Context)
    {
        this.Context = Context;
    }
    protected IAgentContext Context;

    protected virtual void Initializable()
    {
        // ������� ������ ����� ������ � ���������
        //Context = GetComponentInParent<IAgentContext>();
    }

    // ����������� �����: ���������� ���������� ����, ���� �� TRUE, ����� null.
    // ��� � ���� ��� ������ ������ IF/ELSE
    public abstract GOAPFact SenseFact();
}
}
