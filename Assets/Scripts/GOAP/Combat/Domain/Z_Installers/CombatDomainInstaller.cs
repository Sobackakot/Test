using Lucky38.Combat.Contracts.Agent;
using Lucky38.Combat.Domain.Action;
using Lucky38.Combat.Domain.Condition;
using Lucky38.Combat.Domain.Goal;
using Lucky38.Combat.Domain.Plan;
using Lucky38.Combat.Domain.Simulation;
using Lucky38.Combat.Domain.World;
using Zenject;

namespace Lucky38.Combat.Domain.Installers
{
    public sealed class CombatDomainInstaller : Installer<CombatDomainInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<CombatStatePool>().AsSingle();
            Container.Bind<CombatConditionFactory>().AsSingle();
            Container.Bind<CombatState>().FromMethod(context => context.Container.Resolve<CombatStatePool>().RentCopy(null)).AsSingle();
            Container.Bind<ICombatAction>().To<SeekAction>().AsSingle();
            Container.Bind<ICombatAction>().To<ApproachAction>().AsSingle();
            Container.Bind<ICombatAction>().To<StrikeAction>().AsSingle();
            Container.Bind<ICombatAction>().To<EndureAction>().AsSingle();
            Container.Bind<CombatActionCatalog>().AsSingle();
            Container.Bind<ICombatGoalHandler>().To<UnfreezeGoalHandler>().AsSingle();
            Container.Bind<ICombatGoalHandler>().To<KillGoalHandler>().AsSingle();
            Container.Bind<CombatGoalProcessor>().AsSingle();
            Container.Bind<CombatPlanner>().AsSingle();
            Container.Bind<ICombatSimulation>().To<CombatSimulation>().AsSingle();
        }
    }
}
