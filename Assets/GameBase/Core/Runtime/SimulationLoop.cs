using System;
using System.Collections.Generic;

namespace GameBase.Core
{
    // Pure C# tick loop: owns the set of ITickables and applies pause/time scale. Tickables tick by
    // their order, lower first (what carries before what is carried), and in the order they registered
    // within the same order. Registering or unregistering during a tick is safe: removals stop ticking
    // immediately, additions take effect next tick. Zero allocation per tick, O(n) per tick.
    public sealed class SimulationLoop
    {
        private readonly List<ITickable> tickables = new List<ITickable>(64);
        private readonly List<int> orders = new List<int>(64);
        private readonly HashSet<ITickable> registered = new HashSet<ITickable>();
        private readonly List<ITickable> pendingAdd = new List<ITickable>(8);
        private readonly List<int> pendingAddOrders = new List<int>(8);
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
            Register(tickable, 0);
        }

        // order: lower ticks first. A tickable taken out and put back during the same tick keeps its place.
        public void Register(ITickable tickable, int order)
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
                Insert(tickable, order);
                return;
            }

            if (!pendingRemove.Remove(tickable))
            {
                pendingAdd.Add(tickable);
                pendingAddOrders.Add(order);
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
                Remove(tickable);
                return;
            }

            int pending = pendingAdd.IndexOf(tickable);
            if (pending >= 0)
            {
                pendingAdd.RemoveAt(pending);
                pendingAddOrders.RemoveAt(pending);
            }
            else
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
                Remove(pendingRemove[i]);
            }
            pendingRemove.Clear();

            for (int i = 0; i < pendingAdd.Count; i++)
            {
                Insert(pendingAdd[i], pendingAddOrders[i]);
            }
            pendingAdd.Clear();
            pendingAddOrders.Clear();
        }

        // After the last tickable of the same or a lower order.
        private void Insert(ITickable tickable, int order)
        {
            int index = tickables.Count;
            while (index > 0 && orders[index - 1] > order)
            {
                index--;
            }

            tickables.Insert(index, tickable);
            orders.Insert(index, order);
        }

        private void Remove(ITickable tickable)
        {
            int index = tickables.IndexOf(tickable);
            if (index >= 0)
            {
                tickables.RemoveAt(index);
                orders.RemoveAt(index);
            }
        }
    }
}
