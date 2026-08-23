using System.Reflection;
using UnityEngine;

namespace GameBase.Database.Tests
{
    // Second Definition type used only to test type filtering in GameDatabase.
    public sealed class AnotherTestDefinition : Definition
    {
        public static AnotherTestDefinition Create(string id)
        {
            var definition = ScriptableObject.CreateInstance<AnotherTestDefinition>();
            definition.name = "AnotherTestDefinition";
            var idField = typeof(Definition).GetField("id", BindingFlags.Instance | BindingFlags.NonPublic);
            idField.SetValue(definition, id);
            return definition;
        }
    }
}
