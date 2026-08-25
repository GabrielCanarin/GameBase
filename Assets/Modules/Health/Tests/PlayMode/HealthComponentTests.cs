using System.Collections;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GameBase.Modules.Health.Tests
{
    public sealed class HealthComponentTests
    {
        private HealthTestRig rig;

        [TearDown]
        public void TearDown()
        {
            rig?.Destroy();
            rig = null;
        }

        [UnityTest]
        public IEnumerator Awake_CreatesHealthFromDefinition()
        {
            rig = new HealthTestRig(40f, 0f);

            rig.Activate();
            yield return null;

            Assert.IsNotNull(rig.Component.Health);
            Assert.AreEqual(40f, rig.Component.Health.Max);
        }

        [UnityTest]
        public IEnumerator Health_AccessedBeforeAwake_ReturnsSameInstanceAfterAwake()
        {
            rig = new HealthTestRig(40f, 0f);
            var beforeAwake = rig.Component.Health;

            rig.Activate();
            yield return null;

            Assert.AreSame(beforeAwake, rig.Component.Health);
        }

        [UnityTest]
        public IEnumerator Awake_WithRegenAndNoRunner_LogsWarning()
        {
            rig = new HealthTestRig(100f, 5f, withRunner: false);
            LogAssert.Expect(LogType.Warning, new Regex("no SimulationRunner assigned"));

            rig.Activate();
            yield return null;
        }

        [UnityTest]
        public IEnumerator Component_WithRunner_RegeneratesOverFrames()
        {
            rig = new HealthTestRig(100f, 100f);
            rig.Activate();
            rig.Component.TakeDamage(50f);

            yield return null;
            yield return null;

            Assert.Greater(rig.Component.Health.Current, 50f);
        }

        [UnityTest]
        public IEnumerator Disable_UnregistersFromLoop()
        {
            rig = new HealthTestRig(100f, 100f);
            rig.Activate();
            yield return null;
            Assert.AreEqual(1, rig.Runner.Loop.Count);

            rig.Component.enabled = false;
            yield return null;

            Assert.AreEqual(0, rig.Runner.Loop.Count);
        }
    }
}
