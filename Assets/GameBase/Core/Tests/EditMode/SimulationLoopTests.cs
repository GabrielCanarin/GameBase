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

        [Test]
        public void Tick_TickablesRegisteredWithOrders_TicksTheLowerOrderFirst()
        {
            var loop = new SimulationLoop();
            var ticked = new List<string>();
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("later") });
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("earlier") }, -10);

            loop.Tick(0.5f);

            Assert.AreEqual(new[] { "earlier", "later" }, ticked);
        }

        [Test]
        public void Tick_TickablesWithTheSameOrder_TickInTheOrderTheyRegistered()
        {
            var loop = new SimulationLoop();
            var ticked = new List<string>();
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("first of five") }, 5);
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("second of five") }, 5);
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("zero") });

            loop.Tick(0.5f);

            Assert.AreEqual(new[] { "zero", "first of five", "second of five" }, ticked);
        }

        [Test]
        public void Register_WithAnOrderDuringTick_TakesItsPlaceOnTheNextTick()
        {
            var loop = new SimulationLoop();
            var ticked = new List<string>();
            var early = new RecordingTickable { OnTick = _ => ticked.Add("early") };
            var adder = new RecordingTickable();
            adder.OnTick = _ =>
            {
                ticked.Add("adder");
                loop.Register(early, -10);
            };
            loop.Register(adder);
            loop.Tick(0.5f);
            ticked.Clear();

            loop.Tick(0.5f);

            Assert.AreEqual(new[] { "early", "adder" }, ticked);
        }

        [Test]
        public void Unregister_TickableWithAnOrder_LeavesTheOthersInTheirOrder()
        {
            var loop = new SimulationLoop();
            var ticked = new List<string>();
            var middle = new RecordingTickable { OnTick = _ => ticked.Add("middle") };
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("last") }, 10);
            loop.Register(middle);
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("first") }, -10);

            loop.Unregister(middle);
            loop.Register(new RecordingTickable { OnTick = _ => ticked.Add("second") }, -5);
            loop.Tick(0.5f);

            Assert.AreEqual(new[] { "first", "second", "last" }, ticked);
        }

        [Test]
        public void TimeScale_Negative_Throws()
        {
            var loop = new SimulationLoop();

            Assert.Throws<ArgumentOutOfRangeException>(() => loop.TimeScale = -1f);
        }

        [Test]
        public void Register_ThenUnregister_DuringTick_NeverTicks()
        {
            var loop = new SimulationLoop();
            var target = new RecordingTickable();
            var actor = new RecordingTickable();
            actor.OnTick = _ =>
            {
                loop.Register(target);
                loop.Unregister(target);
            };
            loop.Register(actor);

            loop.Tick(0.5f);
            loop.Tick(0.5f);

            Assert.IsEmpty(target.ReceivedDeltaTimes);
            Assert.AreEqual(1, loop.Count);
        }

        [Test]
        public void Unregister_ThenRegister_DuringTick_KeepsTickingOnce()
        {
            var loop = new SimulationLoop();
            var target = new RecordingTickable();
            var actor = new RecordingTickable();
            actor.OnTick = _ =>
            {
                loop.Unregister(target);
                loop.Register(target);
            };
            loop.Register(actor);
            loop.Register(target);

            loop.Tick(0.5f);
            loop.Tick(0.5f);

            Assert.AreEqual(2, target.ReceivedDeltaTimes.Count);
            Assert.AreEqual(2, loop.Count);
        }

        [Test]
        public void Tick_WhenTickableThrows_StillAppliesPendingChanges()
        {
            var loop = new SimulationLoop();
            var added = new RecordingTickable();
            var thrower = new RecordingTickable();
            thrower.OnTick = _ =>
            {
                loop.Register(added);
                throw new InvalidOperationException("boom");
            };
            loop.Register(thrower);

            Assert.Throws<InvalidOperationException>(() => loop.Tick(0.5f));
            loop.Unregister(thrower);
            loop.Tick(0.5f);

            Assert.AreEqual(1, added.ReceivedDeltaTimes.Count);
        }
    }
}
