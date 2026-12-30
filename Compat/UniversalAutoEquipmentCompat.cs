using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Universal Auto Equipment: matching gloves and boots for upgraded troops | gate: always | Postfix: all equipment sets of the troop are finished
internal static class UniversalAutoEquipmentCompat
{
    internal const string ModName = "Universal Auto Equipment";

    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, ModName, typeof(UniversalAutoEquipmentCompat), "UpgradeAllSetsForTroopType", "UniversalAutoEquipment.TroopEquipmentManager");

    private static void Postfix(MobileParty party, CharacterObject troopType)
    {
        if (troopType == null) return;
        if (UniversalAutoEquipmentStoreCompat.HasStore)
        {
            UniversalAutoEquipmentStoreCompat.SweepTroop(party?.StringId, troopType.StringId);
            return;
        }

        // Older versions change the equipment of the troop itself.
        CompatibleGearSweeper.SweepCharacter(troopType);
        CompatibleGearSweeper.SweepEquipment(troopType.Equipment);   // the "main set" it uses when a troop has no other
    }
}
