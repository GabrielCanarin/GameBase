using System;
using NUnit.Framework;

namespace GameBase.Core.Tests
{
    public sealed class ManualClockTests
    {
        [Test]
        public void NewClock_StartsAtZero()
        {
            var clock = new ManualClock();

            Assert.AreEqual(0f, clock.Time);
            Assert.AreEqual(0f, clock.DeltaTime);
        }

        [Test]
        public void Advance_IncreasesTimeBySeconds()
        {
            var clock = new ManualClock();

            clock.Advance(1.5f);
            clock.Advance(0.5f);

            Assert.AreEqual(2f, clock.Time);
        }

        [Test]
        public void Advance_SetsDeltaTimeToLastAdvance()
        {
            var clock = new ManualClock();

            clock.Advance(1.5f);
            clock.Advance(0.25f);

            Assert.AreEqual(0.25f, clock.DeltaTime);
        }

        [Test]
        public void Advance_WithNegativeSeconds_Throws()
        {
            var clock = new ManualClock();

            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(-1f));
        }
    }
}
