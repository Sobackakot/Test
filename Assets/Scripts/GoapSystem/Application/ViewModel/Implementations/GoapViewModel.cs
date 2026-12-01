using Lucky38.Goap.Contracts;
using Lucky38.UnitReact.Core;

namespace Lucky38.Goap.Application
{
    internal sealed class GoapViewModel : IGoapViewModel
    {
        private readonly ReactiveProperty<string> _currentGoal = new(string.Empty);
        private readonly ReactiveProperty<string> _currentAction = new(string.Empty);

        public IReadOnlyReactiveProperty<string> CurrentGoal => _currentGoal;
        public IReadOnlyReactiveProperty<string> CurrentAction => _currentAction;

        public void SetGoal(string goalName) => _currentGoal.Value = goalName ?? string.Empty;
        public void SetAction(string actionName) => _currentAction.Value = actionName ?? string.Empty;

        public void Dispose()
        {
            _currentGoal.Dispose();
            _currentAction.Dispose();
        }
    }
}
