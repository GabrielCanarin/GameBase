using UnityEngine;

namespace GameBase.Database
{
    // Base for all static game data assets. Definitions are read-only at runtime:
    // mutable state lives in simulation classes, never in the asset.
    public abstract class Definition : ScriptableObject
    {
        [SerializeField] private string id;

        public string Id => id;

        protected virtual void OnValidate()
        {
            if (!string.IsNullOrEmpty(id) && !DefinitionId.IsValid(id))
            {
                Debug.LogWarning($"Definition '{name}' has id '{id}', which does not follow {DefinitionId.Format}.", this);
            }
        }
    }
}
