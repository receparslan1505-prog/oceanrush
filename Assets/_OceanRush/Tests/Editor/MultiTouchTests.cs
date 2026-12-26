using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

namespace OceanRush.Tests
{
    public class MultiTouchTests : InputTestFixture
    {
        [Test]
        public void EnhancedTouchKeepsSteeringAndBoostIndependent()
        {
            InputSystem.AddDevice<Touchscreen>();
            EnhancedTouchSupport.Enable();
            try
            {
                var input = new RideInput();
                var safe = Screen.safeArea;
                var left = safe.center - new Vector2(safe.width*.23f,0);
                var right = safe.center + new Vector2(safe.width*.23f,0);
                BeginTouch(2,right);
                Assert.IsTrue(input.Read().Boost);
                BeginTouch(1,left);
                input.Read();
                MoveTouch(1,right);
                var crossed = input.Read();
                Assert.IsTrue(crossed.Boost);
                Assert.Greater(crossed.Stick.x,.9f);
                MoveTouch(2,left);
                Assert.Greater(input.Read().Stick.x,.9f);
                EndTouch(2,left);
                var released = input.Read();
                Assert.IsTrue(released.Release);
                Assert.IsFalse(released.Boost);
                Assert.Greater(released.Stick.x,.9f);
                EndTouch(1,right);
                Assert.AreEqual(Vector2.zero,input.Read().Stick);
            }
            finally { EnhancedTouchSupport.Disable(); }
        }
    }
}
