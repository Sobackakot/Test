using UnityEngine;
using Zenject;

namespace Lucky38.Combat.Installers
{
    [AddComponentMenu("Combat/Actor Context")]
    public sealed class CombatActorContext : MonoInstaller
    {
        public override void InstallBindings()
        {
            CombatMainInstaller.Install(Container);
        }
    }
}
