using System;

namespace Lucky38.Goap.Domain
{

// ����: ����� �� ������?
[Serializable]
public class IsFireLitFact : BooleanFact
{
    public IsFireLitFact(bool isFireLit) : base(isFireLit) { }

    public override GOAPFact Clone()
    {
        return new IsFireLitFact(DesiredValue);
    }

    public override object GetValue()
    {
        throw new NotImplementedException();
    }
}
}
