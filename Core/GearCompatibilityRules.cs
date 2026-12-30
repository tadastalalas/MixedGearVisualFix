using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Core;

// Which gloves and boots can be worn with a body armor without gaps. pair_exceptions.xml always wins over the rules here.
internal static class GearCompatibilityRules
{
    // The only EOE gloves that fit the body armors of Anno Domini.
    private static readonly HashSet<string> AnnoCompatibleEoeGloveMeshes = new(StringComparer.OrdinalIgnoreCase) { "eoe_leathergloves1", "eoe_mailgoves_1" };

    internal static bool IsGloveAllowed(ItemObject? body, ItemObject gloves)
    {
        PairVerdict verdict = PairExceptionList.GetVerdict(body, gloves);
        if (verdict != PairVerdict.None) return verdict == PairVerdict.Allow;

        ItemFamily family = ItemFamilyClassifier.GetFamily(gloves);
        return ItemFamilyClassifier.GetFamily(body) switch
        {
            ItemFamily.Vanilla => family is not (ItemFamily.EOE or ItemFamily.Terra or ItemFamily.Bens),
            ItemFamily.Bens => family != ItemFamily.Vanilla,   // gaps at the arms
            ItemFamily.Anno => family is not (ItemFamily.Vanilla or ItemFamily.Bens) && (family != ItemFamily.EOE || IsEoeGloveForAnno(gloves)),
            _ => true,   // EOE and Terra bodies: every glove fits
        };
    }

    internal static bool IsBootAllowed(ItemObject? body, ItemObject boots)
    {
        PairVerdict verdict = PairExceptionList.GetVerdict(body, boots);
        if (verdict != PairVerdict.None) return verdict == PairVerdict.Allow;

        // Vanilla boots leave a gap at the thighs of the other body armors.
        return ItemFamilyClassifier.GetFamily(body) == ItemFamily.Vanilla || ItemFamilyClassifier.GetFamily(boots) != ItemFamily.Vanilla;
    }

    private static bool IsEoeGloveForAnno(ItemObject gloves) => !string.IsNullOrEmpty(gloves.MultiMeshName) && AnnoCompatibleEoeGloveMeshes.Contains(gloves.MultiMeshName);
}
