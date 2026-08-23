using UnityEngine;

namespace GameBase.Core
{
    [CreateAssetMenu(menuName = "GameBase/Events/Int Event Channel", fileName = "NewIntEventChannel")]
    public sealed class IntEventChannel : EventChannel<int>
    {
    }
}
