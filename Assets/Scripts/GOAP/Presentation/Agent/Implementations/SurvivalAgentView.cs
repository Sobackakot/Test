using Lucky38.Survival.Contracts.Agent;
using Lucky38.Survival.Contracts.Config;
using UnityEngine;
using Zenject;

namespace Lucky38.Survival.Presentation.Agent
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Survival/Agent View")]
    public sealed class SurvivalAgentView : MonoBehaviour
    {
        private ISurvivalCommandGateway _gateway;
        private ISurvivalBalanceProvider _balance;
        private bool _started;

        [Inject]
        public void Construct(ISurvivalCommandGateway gateway, ISurvivalBalanceProvider balance)
        {
            _gateway = gateway;
            _balance = balance;
        }

        private void Start()
        {
            if (_gateway == null || _balance == null) return;
            _gateway.Start(_balance.Capture());
            _started = true;
        }

        private void Update()
        {
            if (!_started || _gateway == null) return;
            _gateway.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_gateway == null) return;
            _gateway.Stop();
            _started = false;
        }
    }
}
