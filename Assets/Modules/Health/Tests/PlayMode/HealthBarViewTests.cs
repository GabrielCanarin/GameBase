using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GameBase.Modules.Health.Tests
{
    public sealed class HealthBarViewTests
    {
        private HealthTestRig rig;
        private GameObject fillObject;

        [TearDown]
        public void TearDown()
        {
            rig?.Destroy();
            rig = null;
        }

        [UnityTest]
        public IEnumerator Damage_ShrinksFillScale()
        {
            rig = new HealthTestRig(100f, 0f);
            fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(rig.Root.transform);
            var view = rig.Root.AddComponent<HealthBarView>();
            HealthTestRig.SetField(view, "source", rig.Component);
            HealthTestRig.SetField(view, "fill", fillObject.transform);

            rig.Activate();
            yield return null;
            Assert.AreEqual(1f, fillObject.transform.localScale.x);

            rig.Component.TakeDamage(50f);

            Assert.AreEqual(0.5f, fillObject.transform.localScale.x);
        }
    }
}
