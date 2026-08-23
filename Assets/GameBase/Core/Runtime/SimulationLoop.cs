using System;
using System.Collections.Generic;

namespace GameBase.Core
{
    // Pure C# tick loop: owns the set of ITickables and applies pause/time scale.
    // Registering or unregistering during a tick is safe; additions take effect next tick.
    public sealed class SimulationLoop
    {
        private readonly List<ITickable> tickables = new List<ITickable>();
        private readonly List<ITickable> tickBuffer = new List<ITickable>();

        public float TimeScale { get; set; } = 1f;
        public bool IsPaused { get; set; }
        public int Count => tickables.Count;

        public void Register(ITickable tickable)
        {
            if (tickable == null)
            {
                throw new ArgumentNullException(nameof(tickable));
            }

            if (!tickables.Contains(tickable))
            {
                tickables.Add(tickable);
            }
        }

        public void Unregister(ITickable tickable)
        {
            tickables.Remove(tickable);
        }

        public void Tick(float rawDeltaTime)
        {
            if (IsPaused)
            {
                return;
            }

            float deltaTime = rawDeltaTime * TimeScale;
            tickBuffer.Clear();
            tickBuffer.AddRange(tickables);

            for (int i = 0; i < tickBuffer.Count; i++)
            {
                if (tickables.Contains(tickBuffer[i]))
                {
                    tickBuffer[i].Tick(deltaTime);
                }
            }
        }
    }
}
