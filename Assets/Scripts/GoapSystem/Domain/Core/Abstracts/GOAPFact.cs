using System;

namespace Lucky38.Goap.Domain
{

[Serializable]
public abstract class GOAPFact
{
    // ���� - ��� ��� ������.
    public string GetKey()
    {
        return GetType().Name;
    }

    // ������ ��� ������������ � ������ � �������
    public abstract object GetValueAsObject();
    public abstract bool IsMatch(GOAPFact factToMatch);
    public abstract GOAPFact Clone();
    public abstract object GetValue();
}
}
