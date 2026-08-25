using System;
using System.Collections.Generic;

namespace GameBase.Database
{
    public static class DatabaseValidator
    {
        public static IReadOnlyList<string> Validate(IReadOnlyList<Definition> definitions)
        {
            var errors = new List<string>();
            var seenIds = new Dictionary<string, Definition>(StringComparer.OrdinalIgnoreCase);

            for (int i = 0; i < definitions.Count; i++)
            {
                var definition = definitions[i];
                if (definition == null)
                {
                    errors.Add($"Entry {i} is null. Remove it or fix the missing asset reference.");
                    continue;
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    errors.Add($"'{definition.name}' has an empty id. Set it to {DefinitionId.Format}.");
                    continue;
                }

                if (!DefinitionId.IsValid(definition.Id))
                {
                    errors.Add($"'{definition.name}' has id '{definition.Id}', which does not follow {DefinitionId.Format}.");
                    continue;
                }

                if (seenIds.TryGetValue(definition.Id, out var other))
                {
                    errors.Add($"Duplicate id '{definition.Id}' used by '{other.name}' and '{definition.name}'.");
                    continue;
                }

                seenIds.Add(definition.Id, definition);
            }

            return errors;
        }
    }
}
