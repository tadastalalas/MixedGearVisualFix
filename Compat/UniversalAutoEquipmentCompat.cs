using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Universal Auto Equipment: matching gloves and boots for upgraded troops | gate: always | Postfix: all equipment sets of the troop are finished
internal static class UniversalAutoEquipmentCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Universal Auto Equipment", typeof(UniversalAutoEquipmentCompat), "UpgradeAllSetsForTroopType", "UniversalAutoEquipment.TroopEquipmentManager");

    private static void Postfix(CharacterObject troopType)
    {
        if (troopType == null) return;
        CompatibleGearSweeper.SweepCharacter(troopType);
        CompatibleGearSweeper.SweepEquipment(troopType.Equipment);   // the "main set" it uses when a troop has no other
    }
}
