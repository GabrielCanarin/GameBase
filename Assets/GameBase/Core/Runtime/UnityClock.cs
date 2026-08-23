namespace GameBase.Core
{
    public sealed class UnityClock : IClock
    {
        public float Time => UnityEngine.Time.time;
        public float DeltaTime => UnityEngine.Time.deltaTime;
    }
}
