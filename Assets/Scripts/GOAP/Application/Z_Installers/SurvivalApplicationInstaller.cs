using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.View;
using Lucky38.Survival.Application.Session;
using Zenject;

namespace Lucky38.Survival.Application.Installers
{
    public sealed class SurvivalApplicationInstaller : Installer<SurvivalApplicationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<SurvivalSessionState>().AsSingle();
            Container.Bind<SurvivalEventLog>().AsSingle();
            Container.Bind<PlanAcquisitionService>().AsSingle();
            Container.Bind<ITickHandler>().To<ExhaustedTickHandler>().AsSingle();
            Container.Bind<ITickHandler>().To<IdleTickHandler>().AsSingle();
            Container.Bind<ITickHandler>().To<ActionProgressTickHandler>().AsSingle();
            Container.Bind<ISurvivalCommandGateway>().To<SurvivalTickUseCase>().AsSingle();
            Container.Bind<ISurvivalSessionRead>().To<SurvivalSessionReadModel>().AsSingle();
            Container.BindInterfacesTo<SurvivalSessionBinder>().AsSingle().NonLazy();
        }
    }
}
