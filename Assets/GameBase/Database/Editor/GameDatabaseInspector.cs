using UnityEditor;
using UnityEngine;

namespace GameBase.Database.Editor
{
    [CustomEditor(typeof(GameDatabase))]
    public sealed class GameDatabaseInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var database = (GameDatabase)target;
            EditorGUILayout.Space();

            if (GUILayout.Button("Collect All Definitions"))
            {
                var count = DefinitionCollector.Collect(database);
                Debug.Log($"GameDatabase: collected {count} definition(s).");
            }

            if (GUILayout.Button("Validate"))
            {
                var errors = DatabaseValidator.Validate(database.Definitions);
                if (errors.Count == 0)
                {
                    Debug.Log($"GameDatabase valid: {database.Definitions.Count} definition(s).");
                }
                else
                {
                    foreach (var error in errors)
                    {
                        Debug.LogError($"GameDatabase: {error}");
                    }
                }
            }
        }
    }
}
