using GameBase.Core;
using UnityEngine;

namespace GameBase.Modules.Health
{
    // Thin adapter: owns the Health simulation built from its definition and
    // keeps it registered in the SimulationRunner loop while enabled.
    public sealed class HealthComponent : MonoBehaviour
    {
        [SerializeField] private HealthDefinition definition;
        [SerializeField] private SimulationRunner runner;

        public Health Health { get; private set; }

        private void Awake()
        {
            Health = definition.Create();
        }

        private void OnEnable()
        {
            if (runner != null)
            {
                runner.Loop.Register(Health);
            }
        }

        private void OnDisable()
        {
            if (runner != null)
            {
                runner.Loop.Unregister(Health);
            }
        }

        public void TakeDamage(float amount)
        {
            Health.TakeDamage(amount);
        }
    }
}
