using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Culture Diversity Mod: matching gloves and boots for its civilian clothes | gate: always | Postfix: ApplyClothing finishes the clothes of agents and heroes
internal static class CultureDiversityModCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Culture Diversity Mod", typeof(CultureDiversityModCompat), "ApplyClothing", "CultureDiversityMod.CivilianClothingPool");

    private static void Postfix(Equipment eq, int? seed) => CompatibleGearSweeper.SweepCivilianClothes(eq, seed);
}
