using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GameBase.Database.Tests
{
    public sealed class DatabaseValidatorTests
    {
        private readonly List<Definition> created = new List<Definition>();

        private Definition NewDefinition(string id, string assetName = "TestDefinition")
        {
            var definition = TestDefinition.Create(id, assetName);
            created.Add(definition);
            return definition;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var definition in created)
            {
                Object.DestroyImmediate(definition);
            }
            created.Clear();
        }

        [Test]
        public void Validate_WithValidDefinitions_ReturnsNoErrors()
        {
            var definitions = new List<Definition>
            {
                NewDefinition("health.dummy"),
                NewDefinition("health.boss")
            };

            var errors = DatabaseValidator.Validate(definitions);

            Assert.IsEmpty(errors);
        }

        [Test]
        public void Validate_WithNullEntry_ReportsError()
        {
            var definitions = new List<Definition> { null };

            var errors = DatabaseValidator.Validate(definitions);

            Assert.AreEqual(1, errors.Count);
        }

        [Test]
        public void Validate_WithEmptyId_ReportsError()
        {
            var definitions = new List<Definition> { NewDefinition("") };

            var errors = DatabaseValidator.Validate(definitions);

            Assert.AreEqual(1, errors.Count);
        }

        [TestCase("health")]
        [TestCase("Health.Dummy")]
        [TestCase("health dummy")]
        [TestCase("health-dummy")]
        public void Validate_WithUnconventionalId_ReportsErrorNamingTheId(string id)
        {
            var definitions = new List<Definition> { NewDefinition(id) };

            var errors = DatabaseValidator.Validate(definitions);

            Assert.AreEqual(1, errors.Count);
            StringAssert.Contains(id, errors[0]);
        }

        [Test]
        public void Validate_WithDuplicateIds_ReportsError()
        {
            var definitions = new List<Definition>
            {
                NewDefinition("health.dummy", "First"),
                NewDefinition("health.dummy", "Second")
            };

            var errors = DatabaseValidator.Validate(definitions);

            Assert.AreEqual(1, errors.Count);
            StringAssert.Contains("health.dummy", errors[0]);
        }
    }
}
