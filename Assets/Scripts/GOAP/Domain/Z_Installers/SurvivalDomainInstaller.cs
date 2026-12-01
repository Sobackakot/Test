using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Domain.Action;
using Lucky38.Survival.Domain.Condition;
using Lucky38.Survival.Domain.Goal;
using Lucky38.Survival.Domain.Inventory;
using Lucky38.Survival.Domain.Plan;
using Lucky38.Survival.Domain.Rule;
using Lucky38.Survival.Domain.Simulation;
using Lucky38.Survival.Domain.Transaction;
using Lucky38.Survival.Domain.World;
using Zenject;

namespace Lucky38.Survival.Domain.Installers
{
    public sealed class SurvivalDomainInstaller : Installer<SurvivalDomainInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<ItemPool>().AsSingle();
            Container.Bind<WorldPool>().AsSingle();
            Container.Bind<PlanNodePool>().AsSingle();
            Container.Bind<WorldConditionFactory>().AsSingle();
            Container.Bind<WorldState>().FromMethod(context => context.Container.Resolve<WorldPool>().RentState()).AsSingle();

            BindActions();
            Container.Bind<ActionCatalog>().AsSingle();

            Container.Bind<IGoalHandler>().FromSubContainerResolve().ByMethod(InstallRecover).AsCached();
            Container.Bind<IGoalHandler>().FromSubContainerResolve().ByMethod(InstallThirst).AsCached();
            Container.Bind<IGoalHandler>().FromSubContainerResolve().ByMethod(InstallEat).AsCached();
            Container.Bind<IGoalHandler>().FromSubContainerResolve().ByMethod(InstallStockpile).AsCached();
            Container.Bind<GoalProcessor>().AsSingle();
            Container.Bind<IGoalQuery>().To<GoalProcessor>().FromResolve();

            Container.Bind<StateHasher>().AsSingle();
            Container.Bind<SurvivalHeuristic>().AsSingle();
            Container.Bind<GoapPlanner>().AsSingle();

            Container.Bind<IClockRule>().To<EnergyClockRule>().AsSingle();
            Container.Bind<IClockRule>().To<HungerClockRule>().AsSingle();
            Container.Bind<IClockRule>().To<ThirstClockRule>().AsSingle();
            Container.Bind<IClockRule>().To<FireClockRule>().AsSingle();
            Container.Bind<IClockRule>().To<ToolWearClockRule>().AsSingle();
            Container.Bind<IClockMessageRule>().To<HungerCrossedMessageRule>().AsSingle();
            Container.Bind<IClockMessageRule>().To<ThirstCrossedMessageRule>().AsSingle();
            Container.Bind<IClockMessageRule>().To<EnergyCrossedMessageRule>().AsSingle();
            Container.Bind<IClockMessageRule>().To<FireOutMessageRule>().AsSingle();
            Container.Bind<IClockMessageRule>().To<ToolBrokenMessageRule>().AsSingle();
            Container.Bind<ClockRulePipeline>().AsSingle();

            Container.Bind<SurvivalBalanceMapper>().AsSingle();
            Container.Bind<WorldFactory>().AsSingle();
            Container.Bind<WorldSnapshotWriter>().AsSingle();
            Container.Bind<SurvivalAggregate>().AsSingle();
            Container.Bind<SurvivalSession>().AsSingle();
            Container.Bind<StateCommitProcessor>().AsSingle();
            Container.Bind<ActionMath>().AsSingle();
            Container.Bind<FailureRule>().AsSingle();
            Container.Bind<ActionExecutionProcessor>().AsSingle();
            Container.Bind<ISurvivalSimulation>().To<SurvivalSimulation>().AsSingle();
        }

        private void BindActions()
        {
            Container.Bind<IActionLogic>().To<EatCookedAction>().AsSingle();
            Container.Bind<IActionLogic>().To<EatRawAction>().AsSingle();
            Container.Bind<IActionLogic>().To<EatReserveAction>().AsSingle();
            Container.Bind<IActionLogic>().To<GatherBerriesAction>().AsSingle();
            Container.Bind<IActionLogic>().To<HuntAction>().AsSingle();
            Container.Bind<IActionLogic>().To<CookFoodAction>().AsSingle();
            Container.Bind<IActionLogic>().To<StoreFoodAction>().AsSingle();
            Container.Bind<IActionLogic>().To<ChopWoodAction>().AsSingle();
            Container.Bind<IActionLogic>().To<LightFireAction>().AsSingle();
            Container.Bind<IActionLogic>().To<MakeCookwareAction>().AsSingle();
            Container.Bind<IActionLogic>().To<MakeAxeAction>().AsSingle();
            Container.Bind<IActionLogic>().To<CraftBowAction>().AsSingle();
            Container.Bind<IActionLogic>().To<CraftAmmoAction>().AsSingle();
            Container.Bind<IActionLogic>().To<FindWeaponAction>().AsSingle();
            Container.Bind<IActionLogic>().To<GatherWaterAction>().AsSingle();
            Container.Bind<IActionLogic>().To<DrinkAction>().AsSingle();
            Container.Bind<IActionLogic>().To<RestAction>().AsSingle();
        }

        private static void InstallRecover(DiContainer sub)
        {
            sub.Bind<IGoalLogic>().To<RecoverEnergyGoal>().AsSingle();
            sub.Bind<IGoalHandler>().To<StandardGoalHandler>().AsSingle();
        }

        private static void InstallThirst(DiContainer sub)
        {
            sub.Bind<IGoalLogic>().To<QuenchThirstGoal>().AsSingle();
            sub.Bind<IGoalHandler>().To<StandardGoalHandler>().AsSingle();
        }

        private static void InstallEat(DiContainer sub)
        {
            sub.Bind<EatEstimateChain>().AsSingle();
            sub.Bind<EatGoal>().AsSingle();
            sub.Bind<IGoalLogic>().To<EatGoal>().FromResolve();
            sub.Bind<StandardGoalHandler>().AsSingle();
            sub.Bind<IGoalHandler>().To<StandardGoalHandler>().FromResolve();
        }

        private static void InstallStockpile(DiContainer sub)
        {
            sub.Bind<StockpileGoal>().AsSingle();
            sub.Bind<IGoalLogic>().To<StockpileGoal>().FromResolve();
            sub.Bind<StockpilePolicy>().AsSingle();
            sub.Bind<StockpileGoalHandler>().AsSingle();
            sub.Bind<IGoalHandler>().To<StockpileGoalHandler>().FromResolve();
        }
    }
}
