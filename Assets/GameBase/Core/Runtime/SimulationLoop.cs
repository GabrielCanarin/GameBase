using System;
using System.Collections.Generic;

namespace GameBase.Core
{
    // Pure C# tick loop: owns the set of ITickables and applies pause/time scale.
    // Registering or unregistering during a tick is safe: removals stop ticking immediately,
    // additions take effect next tick. Zero allocation per tick, O(n) per tick.
    public sealed class SimulationLoop
    {
        private readonly List<ITickable> tickables = new List<ITickable>(64);
        private readonly HashSet<ITickable> registered = new HashSet<ITickable>();
        private readonly List<ITickable> pendingAdd = new List<ITickable>(8);
        private readonly List<ITickable> pendingRemove = new List<ITickable>(8);
        private float timeScale = 1f;
        private bool isTicking;

        public float TimeScale
        {
            get => timeScale;
            set
            {
                if (value < 0f)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "TimeScale cannot be negative. Use IsPaused to stop time.");
                }

                timeScale = value;
            }
        }

        public bool IsPaused { get; set; }
        public int Count => registered.Count;

        public void Register(ITickable tickable)
        {
            if (tickable == null)
            {
                throw new ArgumentNullException(nameof(tickable));
            }

            if (!registered.Add(tickable))
            {
                return;
            }

            if (!isTicking)
            {
                tickables.Add(tickable);
                return;
            }

            if (!pendingRemove.Remove(tickable))
            {
                pendingAdd.Add(tickable);
            }
        }

        public void Unregister(ITickable tickable)
        {
            if (tickable == null || !registered.Remove(tickable))
            {
                return;
            }

            if (!isTicking)
            {
                tickables.Remove(tickable);
                return;
            }

            if (!pendingAdd.Remove(tickable))
            {
                pendingRemove.Add(tickable);
            }
        }

        public void Tick(float rawDeltaTime)
        {
            if (IsPaused)
            {
                return;
            }

            float deltaTime = rawDeltaTime * timeScale;
            isTicking = true;
            try
            {
                for (int i = 0; i < tickables.Count; i++)
                {
                    var tickable = tickables[i];
                    if (registered.Contains(tickable))
                    {
                        tickable.Tick(deltaTime);
                    }
                }
            }
            finally
            {
                isTicking = false;
                ApplyPendingChanges();
            }
        }

        private void ApplyPendingChanges()
        {
            for (int i = 0; i < pendingRemove.Count; i++)
            {
                tickables.Remove(pendingRemove[i]);
            }
            pendingRemove.Clear();

            for (int i = 0; i < pendingAdd.Count; i++)
            {
                tickables.Add(pendingAdd[i]);
            }
            pendingAdd.Clear();
        }
    }
}
