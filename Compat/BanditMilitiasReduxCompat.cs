using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Bandit Militias Redux: matching gloves and boots for bandit heroes | gate: always | Postfix: the finished equipment is the result
// The class is in Core since its version 1.5.7.0, before that it was in Helpers.
internal static class BanditMilitiasReduxCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Bandit Militias Redux", typeof(BanditMilitiasReduxCompat), "BuildViableEquipmentSet",
            "BanditMilitiasRedux.Core.EquipmentPool", "BanditMilitiasRedux.Helpers.EquipmentPool");

    private static void Postfix(Equipment __result) => CompatibleGearSweeper.SweepEquipment(__result);
}
