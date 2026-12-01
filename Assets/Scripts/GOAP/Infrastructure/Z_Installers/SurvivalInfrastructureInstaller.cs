using Lucky38.Survival.Contracts.Config;
using Lucky38.Survival.Contracts.Random;
using Lucky38.Survival.Infrastructure.Config;
using Lucky38.Survival.Infrastructure.Random;
using Zenject;

namespace Lucky38.Survival.Infrastructure.Installers
{
    public sealed class SurvivalInfrastructureInstaller : Installer<SurvivalInfrastructureInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IRandomSource>().To<SystemRandomSource>().AsSingle();
            Container.Bind<DefaultBalanceFactory>().AsSingle();
            Container.Bind<ISurvivalBalanceProvider>().To<SurvivalBalanceProvider>().AsSingle();
        }
    }
}
