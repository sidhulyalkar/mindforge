#if UNITY_INCLUDE_TESTS
using NUnit.Framework;

namespace LuckySeven.Tests
{
    public sealed class LuckyWorldRulesTests
    {
        [Test] public void BlueprintRequiresExactlySevenSeedsAndThreeAlternatingPortals()
        {
            Assert.AreEqual(7, LuckyWorldRules.SeedSequence.Length);
            Assert.AreEqual(3, LuckyWorldRules.PortalSequence.Length);
            Assert.AreEqual(AnimalSense.Wind, LuckyWorldRules.PortalSequence[0]);
            Assert.AreEqual(AnimalSense.Root, LuckyWorldRules.PortalSequence[1]);
            Assert.AreEqual(AnimalSense.Wind, LuckyWorldRules.PortalSequence[2]);
        }

        [Test] public void SenseGateMustBeAuthorizedAndCannotSpawnOnCharacter()
        {
            Assert.IsFalse(LuckyWorldRules.KeepGateOpen(false, false, false));
            Assert.IsFalse(LuckyWorldRules.KeepGateOpen(false, true, false));
            Assert.IsTrue(LuckyWorldRules.KeepGateOpen(true, false, false));
            Assert.IsTrue(LuckyWorldRules.KeepGateOpen(false, true, true));
            Assert.IsFalse(LuckyWorldRules.KeepGateOpen(false, false, true));
        }

        [Test] public void InactiveBridgeCannotMaterializeUnderUnqualifiedPlayer()
        {
            Assert.IsFalse(LuckyWorldRules.KeepFloorSolid(false, true, false));
            Assert.IsTrue(LuckyWorldRules.KeepFloorSolid(true, false, false));
            Assert.IsTrue(LuckyWorldRules.KeepFloorSolid(false, true, true));
            Assert.IsFalse(LuckyWorldRules.KeepFloorSolid(false, false, true));
        }

        [Test] public void RequiredSeedCannotBeCollectedInWrongSense()
        {
            Assert.IsTrue(LuckyWorldRules.CanCollect(AnimalSense.None, AnimalSense.None));
            Assert.IsFalse(LuckyWorldRules.CanCollect(AnimalSense.Wind, AnimalSense.None));
            Assert.IsFalse(LuckyWorldRules.CanCollect(AnimalSense.Root, AnimalSense.Wind));
            Assert.IsTrue(LuckyWorldRules.CanCollect(AnimalSense.Root, AnimalSense.Root));
        }

        [Test] public void MustCollectExactlySevenToFinish()
        {
            Assert.IsFalse(LuckyWorldRules.CanFinish(6));
            Assert.IsTrue(LuckyWorldRules.CanFinish(7));
            Assert.IsFalse(LuckyWorldRules.CanFinish(8));
        }
    }
}
