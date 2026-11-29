#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using TarodevController;
using UnityEngine;

namespace LuckySeven.Tests
{
    public sealed class LuckyMovementPresetTests
    {
        [Test]
        public void DefaultSquirrelStatsHaveHeadroomForRaisedLedges()
        {
            var stats = ScriptableObject.CreateInstance<ScriptableStats>();
            try
            {
                LuckyMovementPresets.ApplySquirrel(stats);
                Assert.Greater(stats.MaxSpeed, 0f);
                Assert.Greater(stats.Acceleration, 0f);
                Assert.Greater(stats.FallAcceleration, 0f);
                Assert.Greater(stats.JumpBuffer, 0f);
                Assert.Greater(stats.CoyoteTime, 0f);
                Assert.Less(stats.GlideMaxFallSpeed, stats.MaxFallSpeed);
                Assert.Less(stats.GlideFallAcceleration, stats.FallAcceleration);
                // A kinematic sanity estimate; must be followed by observed
                // Unity collision tests, not mistaken for a reached platform.
                var height = stats.JumpPower * stats.JumpPower / (2f * stats.FallAcceleration);
                Assert.Greater(height, 2.15f);
            }
            finally { Object.DestroyImmediate(stats); }
        }
    }
}
