using GameBase.TestUtilities;
using UnityEngine;

namespace GameBase.Database.Tests
{
    // Concrete Definition used only by tests. Create builds an instance with a forced id.
    public sealed class TestDefinition : Definition
    {
        public static TestDefinition Create(string id, string assetName = "TestDefinition")
        {
            var definition = ScriptableObject.CreateInstance<TestDefinition>();
            definition.name = assetName;
            SerializedField.Set(definition, "id", id);
            return definition;
        }
    }
}
