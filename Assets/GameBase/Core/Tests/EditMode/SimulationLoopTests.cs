using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace GameBase.Core.Tests
{
    public sealed class SimulationLoopTests
    {
        private sealed class RecordingTickable : ITickable
        {
            public readonly List<float> ReceivedDeltaTimes = new List<float>();
            public Action<float> OnTick;

            public void Tick(float deltaTime)
            {
                ReceivedDeltaTimes.Add(deltaTime);
                OnTick?.Invoke(deltaTime);
            }
        }

        [Test]
        public void Tick_CallsRegisteredTickable_WithDeltaTime()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();
            loop.Register(tickable);

            loop.Tick(0.5f);

            Assert.AreEqual(new[] { 0.5f }, tickable.ReceivedDeltaTimes);
        }

        [Test]
        public void Tick_WithTimeScale_ScalesDeltaTime()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();
            loop.Register(tickable);
            loop.TimeScale = 2f;

            loop.Tick(0.5f);

            Assert.AreEqual(new[] { 1f }, tickable.ReceivedDeltaTimes);
        }

        [Test]
        public void Tick_WhenPaused_DoesNotTick()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();
            loop.Register(tickable);
            loop.IsPaused = true;

            loop.Tick(0.5f);

            Assert.IsEmpty(tickable.ReceivedDeltaTimes);
        }

        [Test]
        public void Unregister_StopsTicking()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();
            loop.Register(tickable);
            loop.Tick(0.5f);

            loop.Unregister(tickable);
            loop.Tick(0.5f);

            Assert.AreEqual(1, tickable.ReceivedDeltaTimes.Count);
        }

        [Test]
        public void Register_SameTickableTwice_TicksOnce()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();

            loop.Register(tickable);
            loop.Register(tickable);
            loop.Tick(0.5f);

            Assert.AreEqual(1, tickable.ReceivedDeltaTimes.Count);
        }

        [Test]
        public void Register_Null_Throws()
        {
            var loop = new SimulationLoop();

            Assert.Throws<ArgumentNullException>(() => loop.Register(null));
        }

        [Test]
        public void Unregister_DuringTick_SkipsRemovedTickable()
        {
            var loop = new SimulationLoop();
            var second = new RecordingTickable();
            var first = new RecordingTickable();
            first.OnTick = _ => loop.Unregister(second);
            loop.Register(first);
            loop.Register(second);

            loop.Tick(0.5f);

            Assert.IsEmpty(second.ReceivedDeltaTimes);
        }

        [Test]
        public void Register_DuringTick_TicksOnNextTick()
        {
            var loop = new SimulationLoop();
            var added = new RecordingTickable();
            var adder = new RecordingTickable();
            adder.OnTick = _ => loop.Register(added);
            loop.Register(adder);

            loop.Tick(0.5f);
            Assert.IsEmpty(added.ReceivedDeltaTimes);

            loop.Tick(0.5f);
            Assert.AreEqual(1, added.ReceivedDeltaTimes.Count);
        }

        [Test]
        public void Count_ReflectsRegisteredTickables()
        {
            var loop = new SimulationLoop();
            var tickable = new RecordingTickable();

            loop.Register(tickable);
            Assert.AreEqual(1, loop.Count);

            loop.Unregister(tickable);
            Assert.AreEqual(0, loop.Count);
        }
    }
}
