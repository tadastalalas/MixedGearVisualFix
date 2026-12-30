using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Balanced Tournament Armor: matching gloves and boots in tournaments | gate: always | Postfix: the finished equipment is the result
internal static class BalancedTournamentArmorCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Balanced Tournament Armor", typeof(BalancedTournamentArmorCompat), "GetParticipantArmor", "BalancedTournamentArmor.BalancedTournamentArmorModel");

    private static void Postfix(ref Equipment __result)
    {
        if (__result == null || !CompatibleGearSweeper.HasMismatch(__result)) return;

        // A copy: the result can be the live equipment of a troop.
        Equipment copy = __result.Clone();
        CompatibleGearSweeper.SweepEquipment(copy);
        __result = copy;
    }
}
