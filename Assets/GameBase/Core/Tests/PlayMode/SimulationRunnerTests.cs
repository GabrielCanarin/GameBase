using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GameBase.Core.Tests
{
    public sealed class SimulationRunnerTests
    {
        private sealed class CountingTickable : ITickable
        {
            public int TickCount { get; private set; }

            public void Tick(float deltaTime)
            {
                TickCount++;
            }
        }

        private GameObject runnerObject;

        [TearDown]
        public void TearDown()
        {
            if (runnerObject != null)
            {
                Object.Destroy(runnerObject);
            }
        }

        [UnityTest]
        public IEnumerator Update_TicksRegisteredTickable()
        {
            runnerObject = new GameObject("SimulationRunner");
            var runner = runnerObject.AddComponent<SimulationRunner>();
            var tickable = new CountingTickable();
            runner.Loop.Register(tickable);

            yield return null;
            yield return null;

            Assert.Greater(tickable.TickCount, 0);
        }

        [UnityTest]
        public IEnumerator DisabledRunner_DoesNotTick()
        {
            runnerObject = new GameObject("SimulationRunner");
            var runner = runnerObject.AddComponent<SimulationRunner>();
            runner.enabled = false;
            var tickable = new CountingTickable();
            runner.Loop.Register(tickable);

            yield return null;
            yield return null;

            Assert.AreEqual(0, tickable.TickCount);
        }
    }
}
