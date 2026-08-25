using System.Collections;
using GameBase.TestUtilities;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace GameBase.Modules.Health.Tests
{
    public sealed class HealthBarViewTests
    {
        private HealthTestRig rig;
        private GameObject fillObject;
        private GameObject viewObject;

        [TearDown]
        public void TearDown()
        {
            rig?.Destroy();
            rig = null;
            if (viewObject != null)
            {
                Object.Destroy(viewObject);
            }
            if (fillObject != null)
            {
                Object.Destroy(fillObject);
            }
        }

        [UnityTest]
        public IEnumerator Damage_ShrinksFillScale()
        {
            rig = new HealthTestRig(100f, 0f);
            fillObject = new GameObject("Fill");
            fillObject.transform.SetParent(rig.Root.transform);
            var view = rig.Root.AddComponent<HealthBarView>();
            SerializedField.Set(view, "source", rig.Component);
            SerializedField.Set(view, "fill", fillObject.transform);

            rig.Activate();
            yield return null;
            Assert.AreEqual(1f, fillObject.transform.localScale.x);

            rig.Component.TakeDamage(50f);

            Assert.AreEqual(0.5f, fillObject.transform.localScale.x);
        }

        [UnityTest]
        public IEnumerator Damage_ViewEnabledBeforeComponentAwake_StillShrinksFill()
        {
            rig = new HealthTestRig(100f, 0f);
            fillObject = new GameObject("Fill");
            viewObject = new GameObject("HealthBar");
            viewObject.SetActive(false);
            var view = viewObject.AddComponent<HealthBarView>();
            SerializedField.Set(view, "source", rig.Component);
            SerializedField.Set(view, "fill", fillObject.transform);

            viewObject.SetActive(true);
            rig.Activate();
            yield return null;
            rig.Component.TakeDamage(25f);

            Assert.AreEqual(0.75f, fillObject.transform.localScale.x);
        }
    }
}
