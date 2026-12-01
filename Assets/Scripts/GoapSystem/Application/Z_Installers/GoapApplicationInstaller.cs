using Lucky38.Goap.Contracts;
using Zenject;

namespace Lucky38.Goap.Application
{
    public sealed class GoapApplicationInstaller : Installer<GoapApplicationInstaller>
    {
        public override void InstallBindings()
        {
            Container.Bind<IGoapViewModel>().To<GoapViewModel>().AsSingle();
            Container.Bind<GOAPPlanner>().AsSingle();
        }
    }
}
