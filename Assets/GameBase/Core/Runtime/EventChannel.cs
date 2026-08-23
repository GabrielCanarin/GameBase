using System;
using UnityEngine;

namespace GameBase.Core
{
    // Base for ScriptableObject event channels: decoupled glue between systems
    // that have no natural reference to each other. Subclass per payload type.
    public abstract class EventChannel<T> : ScriptableObject
    {
        public event Action<T> Raised;

        public void Raise(T value)
        {
            Raised?.Invoke(value);
        }
    }
}
