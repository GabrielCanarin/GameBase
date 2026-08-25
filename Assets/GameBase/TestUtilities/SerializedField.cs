using System;
using System.Reflection;

namespace GameBase.TestUtilities
{
    // Injects [SerializeField] private fields in tests, playing the Inspector's role.
    // Walks base types so fields declared on a parent class (ex.: Definition.id) are found.
    public static class SerializedField
    {
        private const BindingFlags Flags =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public static void Set(object target, string fieldName, object value)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            var type = target.GetType();
            while (type != null)
            {
                var field = type.GetField(fieldName, Flags);
                if (field != null)
                {
                    field.SetValue(target, value);
                    return;
                }

                type = type.BaseType;
            }

            throw new ArgumentException(
                $"'{target.GetType().Name}' has no field named '{fieldName}'. Check the [SerializeField] name.",
                nameof(fieldName));
        }
    }
}
