using System;
using Lucky38.UnitReact.Core;

namespace Lucky38.Character.Contracts.View
{
    public interface ICharacterViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<float> MoveX { get; }
        IReadOnlyReactiveProperty<float> MoveZ { get; }
        void SetMove(float x, float z);
    }
}
