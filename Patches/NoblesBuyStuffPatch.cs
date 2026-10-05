using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace MixedGearVisualFix.Patches
{
    // Sweeps the hero once after NoblesBuyStuff finishes a full town visit (sells + buys).
    [HarmonyPatch]
    internal static class NoblesBuyStuffPatch
    {
        [HarmonyPrepare]
        static bool Prepare() => AccessTools.TypeByName("NoblesBuyStuff.Core.UpgradeService") != null;

        [HarmonyTargetMethod]
        static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("NoblesBuyStuff.Core.UpgradeService"), "ExecuteInternal");

        [HarmonyPostfix]
        static void Postfix(Hero hero)
        {
            if (hero != null) CompatibleGearSweeper.SweepHero(hero);
        }
    }
}