using NUnit.Framework;

namespace OceanRush.Tests
{
    public class SafeBoundsTests
    {
        [TestCase(1920, 1080, 60, 0)]
        [TestCase(1920, 1080, 0, 60)]
        [TestCase(2400, 1080, 90, 12)]
        [TestCase(2400, 1080, 12, 90)]
        [TestCase(2048, 1536, 32, 0)]
        [TestCase(2048, 1536, 0, 32)]
        public void MirroredInsets(int width, int height, int left, int right)
        {
            Assert.IsTrue(SafeBounds.TryNormalize(width, height, left, 24,
                width - right, height - 8, out var bounds));
            Assert.AreEqual(left, bounds.Left * width, 0.001);
            Assert.AreEqual(width - right, bounds.Right * width, 0.001);
            Assert.AreEqual(24, bounds.Bottom * height, 0.001);
            Assert.AreEqual(height - 8, bounds.Top * height, 0.001);
        }

        [Test]
        public void ClipsToScreen()
        {
            Assert.IsTrue(SafeBounds.TryNormalize(100, 50, -1, -1, 101, 51, out var bounds));
            Assert.AreEqual(0f, bounds.Left);
            Assert.AreEqual(0f, bounds.Bottom);
            Assert.AreEqual(1f, bounds.Right);
            Assert.AreEqual(1f, bounds.Top);
        }

        [Test]
        public void RejectsInvalidSnapshots()
        {
            Assert.IsFalse(SafeBounds.TryNormalize(0, 10, 0, 0, 1, 1, out _));
            Assert.IsFalse(SafeBounds.TryNormalize(10, 10, 0, 0, 0, 0, out _));
            Assert.IsFalse(SafeBounds.TryNormalize(10, 10, 12, 0, 20, 10, out _));
        }
    }
}
