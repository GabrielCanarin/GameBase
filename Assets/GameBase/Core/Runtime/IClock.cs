namespace GameBase.Core
{
    public interface IClock
    {
        float Time { get; }
        float DeltaTime { get; }
    }
}
