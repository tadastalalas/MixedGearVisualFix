using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Lord's Gear: matching gloves and boots after a lord went shopping | gate: always | Postfix: the whole visit is finished, the order inside does not matter
internal static class LordsGearCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Lord's Gear", typeof(LordsGearCompat), "TryUpgradeEquipment", "LordsGear.LordEquipmentBehavior");

    private static void Postfix(Hero hero) => CompatibleGearSweeper.SweepHero(hero);
}
