#if UNITY_INCLUDE_TESTS
using System.Collections;
using NUnit.Framework;
using TarodevController;
using UnityEngine;
using UnityEngine.TestTools;

namespace LuckySeven.Tests
{
    public sealed class LuckyLevelPlayModeTests
    {
        [UnityTest]
        public IEnumerator GeneratedLevelHasWorkingMotorAndExactlySevenSeeds()
        {
            var host = new GameObject("Lucky Seven test host");
            var level = host.AddComponent<LuckyGlade>();
            yield return null;

            Assert.AreEqual(7, level.TotalSeeds);
            Assert.AreEqual(3, level.PortalCount);
            var player = GameObject.Find("Flying squirrel");
            Assert.IsNotNull(player);
            Assert.IsNotNull(player.GetComponent<PlayerController>());
            Assert.AreEqual(0f, player.GetComponent<Rigidbody2D>().gravityScale);

            var wind = GameObject.Find("Wind bridge A sense veil");
            var root = GameObject.Find("Root bridge B sense veil");
            Assert.IsNotNull(wind);
            Assert.IsNotNull(root);
            Assert.IsTrue(wind.GetComponent<BoxCollider2D>().enabled);
            Assert.IsTrue(root.GetComponent<BoxCollider2D>().enabled);

            level.SetSense(AnimalSense.Wind);
            Assert.IsFalse(wind.GetComponent<BoxCollider2D>().enabled);
            Assert.IsTrue(root.GetComponent<BoxCollider2D>().enabled);

            level.SetSense(AnimalSense.Root);
            Assert.IsTrue(wind.GetComponent<BoxCollider2D>().enabled);
            Assert.IsFalse(root.GetComponent<BoxCollider2D>().enabled);

            Object.Destroy(host);
            yield return null;
        }
    }
}
