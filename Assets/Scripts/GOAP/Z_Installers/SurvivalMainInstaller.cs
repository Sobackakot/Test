using Lucky38.Survival.Application.Installers;
using Lucky38.Survival.Domain.Installers;
using Lucky38.Survival.Infrastructure.Installers;
using Lucky38.Survival.Presentation.Installers;
using Zenject;

namespace Lucky38.Survival.Installers
{
    public sealed class SurvivalMainInstaller : Installer<SurvivalMainInstaller>
    {
        public override void InstallBindings()
        {
            SurvivalInfrastructureInstaller.Install(Container);
            SurvivalDomainInstaller.Install(Container);
            SurvivalApplicationInstaller.Install(Container);
            SurvivalPresentationInstaller.Install(Container);
        }
    }
}
