using NUnit.Framework;
using UnityEngine;

namespace GameBase.Core.Tests
{
    public sealed class EventChannelTests
    {
        private FloatEventChannel floatChannel;
        private VoidEventChannel voidChannel;

        [SetUp]
        public void SetUp()
        {
            floatChannel = ScriptableObject.CreateInstance<FloatEventChannel>();
            voidChannel = ScriptableObject.CreateInstance<VoidEventChannel>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(floatChannel);
            Object.DestroyImmediate(voidChannel);
        }

        [Test]
        public void Raise_NotifiesSubscriber()
        {
            var received = false;
            voidChannel.Raised += () => received = true;

            voidChannel.Raise();

            Assert.IsTrue(received);
        }

        [Test]
        public void Raise_PassesPayloadToSubscriber()
        {
            var received = 0f;
            floatChannel.Raised += value => received = value;

            floatChannel.Raise(4.2f);

            Assert.AreEqual(4.2f, received);
        }

        [Test]
        public void Raise_AfterUnsubscribe_DoesNotNotify()
        {
            var callCount = 0;
            void Handler(float value) => callCount++;
            floatChannel.Raised += Handler;
            floatChannel.Raised -= Handler;

            floatChannel.Raise(1f);

            Assert.AreEqual(0, callCount);
        }

        [Test]
        public void Raise_WithNoSubscribers_DoesNotThrow()
        {
            Assert.DoesNotThrow(() => floatChannel.Raise(1f));
            Assert.DoesNotThrow(() => voidChannel.Raise());
        }
    }
}
