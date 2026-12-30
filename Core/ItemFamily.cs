namespace MixedGearVisualFix.Core;

// Armor whose pieces are cut the same way.
internal enum ItemFamily
{
    Vanilla,   // the game, Norman Armory, Open Source Armory and everything that is not known
    EOE,
    Terra,
    Anno,

    // TODO-MGVF: never used, ItemFamilyClassifier puts Ben's Ultimate Armory into EOE. Meant: like EOE, but vanilla gloves do not fit its body armors.
    Bens,
}
