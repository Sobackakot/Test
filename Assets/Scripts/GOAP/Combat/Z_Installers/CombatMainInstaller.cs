using Lucky38.Combat.Application.Installers;
using Lucky38.Combat.Domain.Installers;
using Lucky38.Combat.Presentation.Installers;
using Zenject;

namespace Lucky38.Combat.Installers
{
    public sealed class CombatMainInstaller : Installer<CombatMainInstaller>
    {
        public override void InstallBindings()
        {
            CombatDomainInstaller.Install(Container);
            CombatApplicationInstaller.Install(Container);
            CombatPresentationInstaller.Install(Container);
        }
    }
}
