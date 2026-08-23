using System.Reflection;
using GameBase.Core;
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

        public HealthTestRig(float maxHealth, float regenPerSecond)
        {
            Definition = ScriptableObject.CreateInstance<HealthDefinition>();
            SetField(Definition, "maxHealth", maxHealth);
            SetField(Definition, "regenPerSecond", regenPerSecond);

            Root = new GameObject("HealthTestRig");
            Root.SetActive(false);
            Runner = Root.AddComponent<SimulationRunner>();
            Component = Root.AddComponent<HealthComponent>();
            SetField(Component, "definition", Definition);
            SetField(Component, "runner", Runner);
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

        public static void SetField(object target, string fieldName, object value)
        {
            target.GetType()
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(target, value);
        }
    }
}
