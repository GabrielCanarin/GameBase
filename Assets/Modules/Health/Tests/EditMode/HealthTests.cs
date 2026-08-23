using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace GameBase.Modules.Health.Tests
{
    public sealed class HealthTests
    {
        [Test]
        public void Constructor_StartsAtMaxHealth()
        {
            var health = new Health(100f);

            Assert.AreEqual(100f, health.Current);
            Assert.AreEqual(100f, health.Max);
            Assert.IsFalse(health.IsDead);
        }

        [TestCase(0f)]
        [TestCase(-10f)]
        public void Constructor_WithNonPositiveMax_Throws(float maxHealth)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(maxHealth));
        }

        [Test]
        public void Constructor_WithNegativeRegen_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Health(100f, -1f));
        }

        [Test]
        public void TakeDamage_ReducesCurrent()
        {
            var health = new Health(100f);

            health.TakeDamage(30f);

            Assert.AreEqual(70f, health.Current);
        }

        [Test]
        public void TakeDamage_RaisesDamagedWithAmount()
        {
            var health = new Health(100f);
            var damagedAmounts = new List<float>();
            health.Damaged += amount => damagedAmounts.Add(amount);

            health.TakeDamage(30f);

            Assert.AreEqual(new[] { 30f }, damagedAmounts);
        }

        [Test]
        public void TakeDamage_RaisesChangedWithNewCurrent()
        {
            var health = new Health(100f);
            var changedValues = new List<float>();
            health.Changed += value => changedValues.Add(value);

            health.TakeDamage(30f);

            Assert.AreEqual(new[] { 70f }, changedValues);
        }

        [Test]
        public void TakeDamage_DoesNotGoBelowZero()
        {
            var health = new Health(100f);

            health.TakeDamage(250f);

            Assert.AreEqual(0f, health.Current);
        }

        [Test]
        public void TakeDamage_LethalAmount_RaisesDiedOnce()
        {
            var health = new Health(100f);
            var diedCount = 0;
            health.Died += () => diedCount++;

            health.TakeDamage(100f);
            health.TakeDamage(10f);

            Assert.IsTrue(health.IsDead);
            Assert.AreEqual(1, diedCount);
        }

        [Test]
        public void TakeDamage_WhenDead_IsIgnored()
        {
            var health = new Health(100f);
            health.TakeDamage(100f);
            var changedCount = 0;
            health.Changed += _ => changedCount++;

            health.TakeDamage(10f);

            Assert.AreEqual(0f, health.Current);
            Assert.AreEqual(0, changedCount);
        }

        [Test]
        public void TakeDamage_NegativeAmount_Throws()
        {
            var health = new Health(100f);

            Assert.Throws<ArgumentOutOfRangeException>(() => health.TakeDamage(-5f));
        }

        [Test]
        public void TakeDamage_ZeroAmount_RaisesNoEvents()
        {
            var health = new Health(100f);
            var eventCount = 0;
            health.Changed += _ => eventCount++;
            health.Damaged += _ => eventCount++;

            health.TakeDamage(0f);

            Assert.AreEqual(0, eventCount);
        }

        [Test]
        public void Heal_IncreasesCurrent()
        {
            var health = new Health(100f);
            health.TakeDamage(50f);

            health.Heal(20f);

            Assert.AreEqual(70f, health.Current);
        }

        [Test]
        public void Heal_DoesNotExceedMax()
        {
            var health = new Health(100f);
            health.TakeDamage(10f);

            health.Heal(50f);

            Assert.AreEqual(100f, health.Current);
        }

        [Test]
        public void Heal_WhenDead_IsIgnored()
        {
            var health = new Health(100f);
            health.TakeDamage(100f);

            health.Heal(50f);

            Assert.AreEqual(0f, health.Current);
            Assert.IsTrue(health.IsDead);
        }

        [Test]
        public void Heal_NegativeAmount_Throws()
        {
            var health = new Health(100f);

            Assert.Throws<ArgumentOutOfRangeException>(() => health.Heal(-5f));
        }

        [Test]
        public void Heal_AtFullHealth_RaisesNoChanged()
        {
            var health = new Health(100f);
            var changedCount = 0;
            health.Changed += _ => changedCount++;

            health.Heal(10f);

            Assert.AreEqual(0, changedCount);
        }

        [Test]
        public void Tick_WithRegen_IncreasesCurrentByRatePerSecond()
        {
            var health = new Health(100f, 10f);
            health.TakeDamage(50f);

            health.Tick(0.5f);

            Assert.AreEqual(55f, health.Current);
        }

        [Test]
        public void Tick_WithRegen_DoesNotExceedMax()
        {
            var health = new Health(100f, 10f);
            health.TakeDamage(1f);

            health.Tick(10f);

            Assert.AreEqual(100f, health.Current);
        }

        [Test]
        public void Tick_WhenDead_DoesNotRegenerate()
        {
            var health = new Health(100f, 10f);
            health.TakeDamage(100f);

            health.Tick(1f);

            Assert.AreEqual(0f, health.Current);
        }

        [Test]
        public void Tick_WithoutRegen_RaisesNoChanged()
        {
            var health = new Health(100f);
            health.TakeDamage(50f);
            var changedCount = 0;
            health.Changed += _ => changedCount++;

            health.Tick(1f);

            Assert.AreEqual(0, changedCount);
        }
    }
}
