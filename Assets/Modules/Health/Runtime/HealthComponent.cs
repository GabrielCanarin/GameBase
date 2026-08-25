using System;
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

        private Health health;

        // Created on first access, so a view on another GameObject can subscribe in its
        // OnEnable no matter which object Unity happens to Awake first.
        public Health Health
        {
            get
            {
                EnsureCreated();
                return health;
            }
        }

        private void Awake()
        {
            EnsureCreated();
            if (runner == null && health.RegenPerSecond > 0f)
            {
                Debug.LogWarning(
                    $"HealthComponent on '{name}' has regeneration but no SimulationRunner assigned, so it will never tick.",
                    this);
            }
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

        public void Heal(float amount)
        {
            Health.Heal(amount);
        }

        private void EnsureCreated()
        {
            if (health != null)
            {
                return;
            }

            if (definition == null)
            {
                throw new InvalidOperationException(
                    $"HealthComponent on '{name}' has no HealthDefinition assigned. Assign one in the Inspector.");
            }

            health = definition.Create();
        }
    }
}
