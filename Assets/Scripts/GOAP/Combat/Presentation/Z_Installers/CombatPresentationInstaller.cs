using Lucky38.Combat.Presentation.Actor;
using Zenject;

namespace Lucky38.Combat.Presentation.Installers
{
    public sealed class CombatPresentationInstaller : Installer<CombatPresentationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<CombatTargetRegistry>().FromInstance(CombatTargetRegistry.Shared).AsSingle();
        }
    }
}
