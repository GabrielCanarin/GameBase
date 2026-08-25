using System.Collections.Generic;
using GameBase.Database;
using NUnit.Framework;
using UnityEditor;

namespace Game.Tests
{
    // Content tests: validate the real GameDatabase.asset so a forgotten "Collect" or a bad id
    // fails the suite instead of failing at runtime.
    public sealed class ProjectDatabaseTests
    {
        private const string DatabasePath = "Assets/_Project/Data/GameDatabase.asset";

        private static GameDatabase LoadDatabase()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            Assert.IsNotNull(database, $"Missing {DatabasePath}. Run GameBase > Seed Template Assets.");
            return database;
        }

        [Test]
        public void GameDatabaseAsset_PassesValidation()
        {
            var database = LoadDatabase();

            var errors = DatabaseValidator.Validate(database.Definitions);

            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void GameDatabaseAsset_ContainsEveryDefinitionAssetInProject()
        {
            var database = LoadDatabase();
            var guids = AssetDatabase.FindAssets("t:Definition", new[] { "Assets" });
            var missing = new List<string>();

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var definition = AssetDatabase.LoadAssetAtPath<Definition>(path);
                if (definition != null && !Contains(database.Definitions, definition))
                {
                    missing.Add(path);
                }
            }

            Assert.IsEmpty(missing,
                "Definition assets not registered in GameDatabase (click Collect All Definitions):\n" + string.Join("\n", missing));
        }

        private static bool Contains(IReadOnlyList<Definition> definitions, Definition target)
        {
            for (int i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] == target)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
