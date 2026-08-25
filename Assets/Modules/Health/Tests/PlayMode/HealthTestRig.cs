using GameBase.Core;
using GameBase.TestUtilities;
using UnityEngine;

namespace GameBase.Modules.Health.Tests
{
    // Builds a wired HealthComponent scene rig for PlayMode tests.
    // Objects start inactive so serialized fields can be injected before Awake runs.
    public sealed class HealthTestRig
    {
        public GameObject Root { get; }
        public SimulationRunner Runner { get; }
        public HealthComponent Component { get; }
        public HealthDefinition Definition { get; }

        public HealthTestRig(float maxHealth, float regenPerSecond, bool withRunner = true)
        {
            Definition = ScriptableObject.CreateInstance<HealthDefinition>();
            SerializedField.Set(Definition, "maxHealth", maxHealth);
            SerializedField.Set(Definition, "regenPerSecond", regenPerSecond);

            Root = new GameObject("HealthTestRig");
            Root.SetActive(false);
            if (withRunner)
            {
                Runner = Root.AddComponent<SimulationRunner>();
            }
            Component = Root.AddComponent<HealthComponent>();
            SerializedField.Set(Component, "definition", Definition);
            SerializedField.Set(Component, "runner", Runner);
        }

        public void Activate()
        {
            Root.SetActive(true);
        }

        public void Destroy()
        {
            Object.Destroy(Root);
            Object.Destroy(Definition);
        }
    }
}
