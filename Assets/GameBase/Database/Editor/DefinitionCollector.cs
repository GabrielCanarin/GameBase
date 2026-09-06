using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GameBase.Database.Editor
{
    // Fills the GameDatabase definitions list from every Definition asset in the project.
    // CollectAndValidate is the batchmode entry point (-executeMethod).
    public static class DefinitionCollector
    {
        public static int Collect(GameDatabase database)
        {
            var guids = AssetDatabase.FindAssets("t:Definition");
            var found = new List<Definition>();

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var definition = AssetDatabase.LoadAssetAtPath<Definition>(path);
                if (definition != null)
                {
                    found.Add(definition);
                }
            }

            found.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));

            var serialized = new SerializedObject(database);
            var listProperty = serialized.FindProperty("definitions");
            listProperty.ClearArray();
            for (int i = 0; i < found.Count; i++)
            {
                listProperty.InsertArrayElementAtIndex(i);
                listProperty.GetArrayElementAtIndex(i).objectReferenceValue = found[i];
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssets();
            return found.Count;
        }

        public static void CollectAndValidate()
        {
            var database = FindDatabase();
            var count = Collect(database);
            var errors = DatabaseValidator.Validate(database.Definitions);

            if (errors.Count > 0)
            {
                foreach (var error in errors)
                {
                    Debug.LogError($"GameDatabase: {error}");
                }
                if (Application.isBatchMode)
                {
                    EditorApplication.Exit(1);
                }
                return;
            }

            Debug.Log($"GameDatabase ok: {count} definition(s) collected and validated.");
            if (Application.isBatchMode)
            {
                EditorApplication.Exit(0);
            }
        }

        public static GameDatabase FindDatabase()
        {
            var guids = AssetDatabase.FindAssets("t:GameDatabase");
            if (guids.Length == 0)
            {
                throw new System.InvalidOperationException(
                    "No GameDatabase asset found. Create one via Assets > Create > GameBase > Database > Game Database.");
            }

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<GameDatabase>(path);
        }
    }
}
