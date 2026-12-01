// ������: NumericFact.cs
using System;

namespace Lucky38.Goap.Domain
{

[Serializable]
public abstract class NumericFact : GOAPFact
{
    public int CurrentValue { get; protected set; }

    // ...

    // *** ���������� GetValue() ***
    public override object GetValue()
    {
        return CurrentValue;
    }
}
}
