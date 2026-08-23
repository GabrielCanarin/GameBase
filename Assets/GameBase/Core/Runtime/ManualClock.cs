using System;

namespace GameBase.Core
{
    // Test double for IClock: time only moves when Advance is called.
    public sealed class ManualClock : IClock
    {
        public float Time { get; private set; }
        public float DeltaTime { get; private set; }

        public void Advance(float seconds)
        {
            if (seconds < 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(seconds), "Cannot advance time backwards.");
            }

            DeltaTime = seconds;
            Time += seconds;
        }
    }
}
