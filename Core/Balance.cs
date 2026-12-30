namespace MixedGearVisualFix.Core;

// Numbers of the search for a replacement.
internal static class Balance
{
    // Items up to this many armor tiers worse than the best match can be picked, too, so that not everyone wears the same.
    internal const float TierBand = 1f;

    // Turn the seed of Culture Diversity Mod into a pick. It uses the offsets 1 to 4 itself, so 101 gives an independent pick.
    internal const int SeedFactor = 31;
    internal const int SeedOffset = 101;
}
