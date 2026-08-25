using System.IO;
using GameBase.Core;
using GameBase.Database;
using GameBase.Database.Editor;
using GameBase.Modules.Health;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Game.Editor
{
    // Creates the template's seed assets and wires the Main scene.
    // Safe to run more than once; also callable via -executeMethod in batchmode.
    public static class TemplateAssetSeeder
    {
        private const string DatabasePath = "Assets/_Project/Data/GameDatabase.asset";
        private const string HealthDummyPath = "Assets/_Project/Data/Definitions/Health/Health_Dummy.asset";
        private const string MainScenePath = "Assets/_Project/Scenes/Main.unity";

        [MenuItem("GameBase/Seed Template Assets")]
        public static void SeedAll()
        {
            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            if (database == null)
            {
                EnsureFolder(DatabasePath);
                database = ScriptableObject.CreateInstance<GameDatabase>();
                AssetDatabase.CreateAsset(database, DatabasePath);
            }

            if (AssetDatabase.LoadAssetAtPath<HealthDefinition>(HealthDummyPath) == null)
            {
                EnsureFolder(HealthDummyPath);
                var dummy = ScriptableObject.CreateInstance<HealthDefinition>();
                AssetDatabase.CreateAsset(dummy, HealthDummyPath);

                var serialized = new SerializedObject(dummy);
                serialized.FindProperty("id").stringValue = "health.dummy";
                serialized.FindProperty("maxHealth").floatValue = 100f;
                serialized.FindProperty("regenPerSecond").floatValue = 5f;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(dummy);
            }

            var count = DefinitionCollector.Collect(database);
            Debug.Log($"TemplateAssetSeeder: database seeded with {count} definition(s).");

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        [MenuItem("GameBase/Setup Main Scene")]
        public static void SetupMainScene()
        {
            var scene = EditorSceneManager.OpenScene(MainScenePath, OpenSceneMode.Single);
            var systemsObject = GameObject.Find("GameSystems");
            if (systemsObject == null)
            {
                systemsObject = new GameObject("GameSystems");
            }

            var runner = systemsObject.GetComponent<SimulationRunner>();
            if (runner == null)
            {
                runner = systemsObject.AddComponent<SimulationRunner>();
            }

            var bootstrap = systemsObject.GetComponent<GameBootstrap>();
            if (bootstrap == null)
            {
                bootstrap = systemsObject.AddComponent<GameBootstrap>();
            }

            var database = AssetDatabase.LoadAssetAtPath<GameDatabase>(DatabasePath);
            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("database").objectReferenceValue = database;
            serialized.FindProperty("simulationRunner").objectReferenceValue = runner;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("TemplateAssetSeeder: Main scene wired with GameSystems.");

            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        private static void EnsureFolder(string assetPath)
        {
            var folder = Path.GetDirectoryName(assetPath);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                AssetDatabase.Refresh();
            }
        }
    }
}
