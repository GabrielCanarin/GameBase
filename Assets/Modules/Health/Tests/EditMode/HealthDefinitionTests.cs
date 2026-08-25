using GameBase.TestUtilities;
using NUnit.Framework;
using UnityEngine;

namespace GameBase.Modules.Health.Tests
{
    public sealed class HealthDefinitionTests
    {
        private HealthDefinition definition;

        [SetUp]
        public void SetUp()
        {
            definition = ScriptableObject.CreateInstance<HealthDefinition>();
            SerializedField.Set(definition, "maxHealth", 40f);
            SerializedField.Set(definition, "regenPerSecond", 2f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(definition);
        }

        [Test]
        public void Create_ReturnsHealthWithDefinitionValues()
        {
            var health = definition.Create();

            Assert.AreEqual(40f, health.Max);
            Assert.AreEqual(40f, health.Current);
            Assert.AreEqual(2f, health.RegenPerSecond);
        }
    }
}
