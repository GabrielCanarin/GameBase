using NUnit.Framework;

namespace GameBase.Database.Tests
{
    public sealed class DefinitionIdTests
    {
        [TestCase("health.dummy")]
        [TestCase("health.boss_final")]
        [TestCase("item.sword_2")]
        public void IsValid_WithConventionalId_ReturnsTrue(string id)
        {
            Assert.IsTrue(DefinitionId.IsValid(id));
        }

        [TestCase("")]
        [TestCase(null)]
        [TestCase("health")]
        [TestCase("Health.Dummy")]
        [TestCase("health dummy")]
        [TestCase("health.boss.final")]
        [TestCase(".dummy")]
        [TestCase("health.")]
        [TestCase("health-dummy")]
        public void IsValid_WithUnconventionalId_ReturnsFalse(string id)
        {
            Assert.IsFalse(DefinitionId.IsValid(id));
        }
    }
}
