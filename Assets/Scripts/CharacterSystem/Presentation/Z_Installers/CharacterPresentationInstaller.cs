using Lucky38.Character.Contracts.View;
using Lucky38.Character.Presentation.ViewModel;
using Zenject;

namespace Lucky38.Character.Presentation.Installers
{
    public sealed class CharacterPresentationInstaller : Installer<CharacterPresentationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ICharacterViewModel>().To<CharacterViewModel>().AsTransient();
        }
    }
}
