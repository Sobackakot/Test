using System;
using Lucky38.UnitReact.Core;

namespace Lucky38.Goap.Application
{
    public interface IGoapViewModel : IDisposable
    {
        IReadOnlyReactiveProperty<string> CurrentGoal { get; }
        IReadOnlyReactiveProperty<string> CurrentAction { get; }
        void SetGoal(string goalName);
        void SetAction(string actionName);
    }
}
