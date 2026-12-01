using Lucky38.Character.Contracts.View;
using Lucky38.UnitReact.Core;

namespace Lucky38.Character.Presentation.ViewModel
{
    internal sealed class CharacterViewModel : ICharacterViewModel
    {
        private readonly ReactiveProperty<float> _moveX = new(0f);
        private readonly ReactiveProperty<float> _moveZ = new(0f);

        public IReadOnlyReactiveProperty<float> MoveX => _moveX;
        public IReadOnlyReactiveProperty<float> MoveZ => _moveZ;

        public void SetMove(float x, float z)
        {
            _moveX.Value = x;
            _moveZ.Value = z;
        }

        public void Dispose()
        {
            _moveX.Dispose();
            _moveZ.Dispose();
        }
    }
}
