using UnityEngine;

namespace GameBase.Core
{
    [CreateAssetMenu(menuName = "GameBase/Events/Float Event Channel", fileName = "NewFloatEventChannel")]
    public sealed class FloatEventChannel : EventChannel<float>
    {
    }
}
