using System.Collections.Generic;
using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Dress The Wanderer: matching gloves and boots for the heroes it dressed | gate: always | Postfix: runs when all heroes are dressed
internal static class DressTheWandererCompat
{
    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, "Dress The Wanderer", typeof(DressTheWandererCompat), "DressAllHeroes", "DressTheWanderer.DressTheWanderer");

    private static void Postfix(IEnumerable<Hero> heroes)
    {
        if (heroes == null) return;
        foreach (Hero? hero in heroes)
        {
            if (hero?.CharacterObject is not { } character) continue;
            CompatibleGearSweeper.SweepEquipment(character.Equipment);   // the object Dress The Wanderer writes to
            CompatibleGearSweeper.SweepCharacter(character);
        }
    }
}
