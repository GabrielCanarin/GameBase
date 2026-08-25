using System;
using System.Collections.Generic;
using GameBase.TestUtilities;
using NUnit.Framework;
using UnityEngine;

namespace GameBase.Database.Tests
{
    public sealed class GameDatabaseTests
    {
        private readonly List<UnityEngine.Object> created = new List<UnityEngine.Object>();

        private GameDatabase NewDatabase(params Definition[] definitions)
        {
            var database = ScriptableObject.CreateInstance<GameDatabase>();
            created.Add(database);
            SerializedField.Set(database, "definitions", new List<Definition>(definitions));
            return database;
        }

        private Definition NewDefinition(string id, string assetName = "TestDefinition")
        {
            var definition = TestDefinition.Create(id, assetName);
            created.Add(definition);
            return definition;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var item in created)
            {
                UnityEngine.Object.DestroyImmediate(item);
            }
            created.Clear();
        }

        [Test]
        public void Initialize_WithValidData_SetsIsInitialized()
        {
            var database = NewDatabase(NewDefinition("health.dummy"));

            database.Initialize();

            Assert.IsTrue(database.IsInitialized);
        }

        [Test]
        public void Initialize_WithDuplicateIds_Throws()
        {
            var database = NewDatabase(
                NewDefinition("health.dummy", "First"),
                NewDefinition("health.dummy", "Second"));

            Assert.Throws<InvalidOperationException>(() => database.Initialize());
        }

        [Test]
        public void Get_WithKnownId_ReturnsDefinition()
        {
            var definition = NewDefinition("health.dummy");
            var database = NewDatabase(definition);
            database.Initialize();

            var result = database.Get<TestDefinition>("health.dummy");

            Assert.AreSame(definition, result);
        }

        [Test]
        public void Get_WithUnknownId_ThrowsWithHelpfulMessage()
        {
            var database = NewDatabase(NewDefinition("health.dummy"));
            database.Initialize();

            var exception = Assert.Throws<KeyNotFoundException>(
                () => database.Get<TestDefinition>("health.missing"));

            StringAssert.Contains("health.missing", exception.Message);
        }

        [Test]
        public void Get_WithWrongType_ThrowsNamingActualType()
        {
            var other = AnotherTestDefinition.Create("item.sword");
            created.Add(other);
            var database = NewDatabase(other);
            database.Initialize();

            var exception = Assert.Throws<InvalidCastException>(
                () => database.Get<TestDefinition>("item.sword"));

            StringAssert.Contains("AnotherTestDefinition", exception.Message);
        }

        [Test]
        public void Get_WithoutInitialize_InitializesLazily()
        {
            var definition = NewDefinition("health.dummy");
            var database = NewDatabase(definition);

            var result = database.Get<TestDefinition>("health.dummy");

            Assert.AreSame(definition, result);
            Assert.IsTrue(database.IsInitialized);
        }

        [Test]
        public void Get_IsCaseInsensitive()
        {
            var definition = NewDefinition("health.dummy");
            var database = NewDatabase(definition);
            database.Initialize();

            var result = database.Get<TestDefinition>("Health.Dummy");

            Assert.AreSame(definition, result);
        }

        [Test]
        public void TryGet_WithKnownId_ReturnsTrue()
        {
            var definition = NewDefinition("health.dummy");
            var database = NewDatabase(definition);
            database.Initialize();

            var found = database.TryGet<TestDefinition>("health.dummy", out var result);

            Assert.IsTrue(found);
            Assert.AreSame(definition, result);
        }

        [Test]
        public void TryGet_WithUnknownId_ReturnsFalse()
        {
            var database = NewDatabase(NewDefinition("health.dummy"));
            database.Initialize();

            var found = database.TryGet<TestDefinition>("health.missing", out var result);

            Assert.IsFalse(found);
            Assert.IsNull(result);
        }

        [Test]
        public void GetAll_ReturnsAllDefinitionsOfType()
        {
            var database = NewDatabase(
                NewDefinition("health.dummy"),
                NewDefinition("health.boss"));
            database.Initialize();

            var all = database.GetAll<TestDefinition>();

            Assert.AreEqual(2, all.Count);
        }

        [Test]
        public void TryGet_WithWrongType_ReturnsFalse()
        {
            var other = AnotherTestDefinition.Create("item.sword");
            created.Add(other);
            var database = NewDatabase(other);
            database.Initialize();

            var found = database.TryGet<TestDefinition>("item.sword", out _);

            Assert.IsFalse(found);
        }

        [Test]
        public void GetAll_ExcludesOtherDefinitionTypes()
        {
            var other = AnotherTestDefinition.Create("item.sword");
            created.Add(other);
            var database = NewDatabase(NewDefinition("health.dummy"), other);
            database.Initialize();

            var all = database.GetAll<TestDefinition>();

            Assert.AreEqual(1, all.Count);
        }
    }
}
