using GameBase.TestUtilities;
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
            SerializedField.Set(definition, "id", id);
            return definition;
        }
    }
}
