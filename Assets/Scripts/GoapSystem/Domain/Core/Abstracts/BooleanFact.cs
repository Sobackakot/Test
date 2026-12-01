using System;

namespace Lucky38.Goap.Domain
{

[Serializable]
public abstract class BooleanFact : GOAPFact
{
    // ��������, ������� ��������� ��� ����������� ��� ����� ����������� �������.
    public bool DesiredValue;

    public BooleanFact(bool desiredValue)
    {
        DesiredValue = desiredValue;
    }

    public override object GetValueAsObject() => DesiredValue;

    public override bool IsMatch(GOAPFact factToMatch)
    {
        if (factToMatch is BooleanFact otherBoolFact)
        {
            return DesiredValue == otherBoolFact.DesiredValue;
        }
        return false;
    }
    public override GOAPFact Clone()
    {
        // ������������ ������ ���� ����������� � �������� �����������
        throw new NotImplementedException("Clone must be implemented in concrete BooleanFact subclasses.");
    }
    public override object GetValue()
    {
        return DesiredValue;
    }
}
}
