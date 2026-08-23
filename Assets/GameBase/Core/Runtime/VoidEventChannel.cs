using System;
using UnityEngine;

namespace GameBase.Core
{
    [CreateAssetMenu(menuName = "GameBase/Events/Void Event Channel", fileName = "NewVoidEventChannel")]
    public sealed class VoidEventChannel : ScriptableObject
    {
        public event Action Raised;

        public void Raise()
        {
            Raised?.Invoke();
        }
    }
}
