using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: NoblesBuyStuff: matching gloves and boots after a noble went shopping | gate: always | Postfix: the whole visit (selling and buying) is finished
internal static class NoblesBuyStuffCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "NoblesBuyStuff", typeof(NoblesBuyStuffCompat), "ExecuteInternal", "NoblesBuyStuff.Core.UpgradeService");

    private static void Postfix(Hero hero) => CompatibleGearSweeper.SweepHero(hero);
}
