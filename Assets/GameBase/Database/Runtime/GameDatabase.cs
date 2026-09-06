using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameBase.Database
{
    // Root catalog of every Definition in the game, indexed by id.
    // ALWAYS START WITH THE DATA: gameplay values live in Definitions, never hardcoded.
    [CreateAssetMenu(menuName = "GameBase/Database/Game Database", fileName = "GameDatabase")]
    public sealed class GameDatabase : ScriptableObject
    {
        [SerializeField] private List<Definition> definitions = new List<Definition>();

        private Dictionary<string, Definition> definitionsById;

        public bool IsInitialized => definitionsById != null;
        public IReadOnlyList<Definition> Definitions => definitions;

        public void Initialize()
        {
            var errors = DatabaseValidator.Validate(definitions);
            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    $"GameDatabase '{name}' is invalid:\n" + string.Join("\n", errors));
            }

            definitionsById = new Dictionary<string, Definition>(definitions.Count, StringComparer.OrdinalIgnoreCase);
            foreach (var definition in definitions)
            {
                definitionsById.Add(definition.Id, definition);
            }
        }

        public T Get<T>(string id) where T : Definition
        {
            if (TryGet<T>(id, out var definition))
            {
                return definition;
            }

            if (definitionsById.TryGetValue(id, out var otherType))
            {
                throw new InvalidCastException(
                    $"Definition '{id}' in GameDatabase '{name}' is a {otherType.GetType().Name}, not a {typeof(T).Name}.");
            }

            throw new KeyNotFoundException(
                $"No {typeof(T).Name} with id '{id}' in GameDatabase '{name}'. " +
                "Check the asset id and whether it was collected into the definitions list.");
        }

        public bool TryGet<T>(string id, out T definition) where T : Definition
        {
            EnsureInitialized();
            definition = null;

            if (definitionsById.TryGetValue(id, out var found) && found is T typed)
            {
                definition = typed;
                return true;
            }

            return false;
        }

        public IReadOnlyList<T> GetAll<T>() where T : Definition
        {
            EnsureInitialized();
            var result = new List<T>();

            foreach (var definition in definitions)
            {
                if (definition is T typed)
                {
                    result.Add(typed);
                }
            }

            return result;
        }

        private void EnsureInitialized()
        {
            if (!IsInitialized)
            {
                Initialize();
            }
        }
    }
}
