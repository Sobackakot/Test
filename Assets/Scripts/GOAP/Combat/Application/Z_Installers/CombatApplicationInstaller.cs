using Lucky38.Combat.Application.Session;
using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Contracts.View;
using Zenject;

namespace Lucky38.Combat.Application.Installers
{
    public sealed class CombatApplicationInstaller : Installer<CombatApplicationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<CombatSessionState>().AsSingle();
            Container.Bind<ICombatTickHandler>().To<CombatStepHandler>().AsSingle();
            Container.Bind<ICombatTickHandler>().To<CombatAcquireHandler>().AsSingle();
            Container.Bind<ICombatCommandGateway>().To<CombatTickUseCase>().AsSingle();
            Container.Bind<ICombatRead>().To<CombatReadModel>().AsSingle();
        }
    }
}
