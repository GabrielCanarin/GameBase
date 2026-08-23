using System.Reflection;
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
            SetField("maxHealth", 40f);
            SetField("regenPerSecond", 2f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(definition);
        }

        private void SetField(string fieldName, object value)
        {
            typeof(HealthDefinition)
                .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(definition, value);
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
