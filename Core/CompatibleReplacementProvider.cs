using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace MixedGearVisualFix.Core;

// Finds gloves and boots that fit a body armor: same culture if possible, and close to its tier.
internal static class CompatibleReplacementProvider
{
    private static List<ItemObject>? _allGloves;
    private static List<ItemObject>? _allBoots;

    // The items belong to the running game. Called on every campaign start.
    internal static void Reset()
    {
        _allGloves = null;
        _allBoots = null;
    }

    // Civilian outfits only get civilian gloves. None fits = no gloves.
    internal static ItemObject? GetReplacementGlove(ItemObject? body, bool civilian)
    {
        EnsureBuilt();
        return Pick(_allGloves!, body, isGlove: true, civilian ? IsCivilianItem : null);
    }

    // Civilian outfits get civilian boots. None fits = any boots, nobody walks barefoot.
    internal static ItemObject? GetReplacementBoot(ItemObject? body, bool civilian)
    {
        EnsureBuilt();
        ItemObject? boots = civilian ? Pick(_allBoots!, body, isGlove: false, IsCivilianItem) : null;
        return boots ?? Pick(_allBoots!, body, isGlove: false);
    }

    // False for gloves or boots that do not fit the body armor when no civilian piece could replace them.
    internal static bool IsCivilianPieceUsable(ItemObject? body, ItemObject piece)
    {
        EnsureBuilt();
        return piece.ItemType switch
        {
            ItemObject.ItemTypeEnum.HandArmor => GearCompatibilityRules.IsGloveAllowed(body, piece) || Pick(_allGloves!, body, isGlove: true, IsCivilianItem) != null,
            ItemObject.ItemTypeEnum.LegArmor => GearCompatibilityRules.IsBootAllowed(body, piece) || Pick(_allBoots!, body, isGlove: false, IsCivilianItem) != null,
            _ => true,
        };
    }

    // The same seed always gives the same boots.
    internal static ItemObject? GetReplacementCivilianBoot(ItemObject? body, int? seed)
    {
        EnsureBuilt();
        return Pick(_allBoots!, body, isGlove: false, IsCivilianMaterial, seed);
    }

    private static void EnsureBuilt()
    {
        if (_allGloves != null && _allBoots != null) return;

        List<ItemObject> gloves = [];
        List<ItemObject> boots = [];
        if (MBObjectManager.Instance?.GetObjectTypeList<ItemObject>() is { } items)
        {
            for (int i = 0; i < items.Count; i++)
            {
                ItemObject? item = items[i];
                if (item == null) continue;
                if (item.ItemType == ItemObject.ItemTypeEnum.HandArmor) gloves.Add(item);
                else if (item.ItemType == ItemObject.ItemTypeEnum.LegArmor) boots.Add(item);
            }
        }

        _allGloves = gloves;
        _allBoots = boots;
    }

    private static ItemObject? Pick(List<ItemObject> pool, ItemObject? body, bool isGlove, Predicate<ItemObject>? filter = null, int? seed = null)
    {
        List<ItemObject> compatible = [];
        for (int i = 0; i < pool.Count; i++)
        {
            ItemObject candidate = pool[i];
            if (filter != null && !filter(candidate)) continue;
            bool allowed = isGlove ? GearCompatibilityRules.IsGloveAllowed(body, candidate) : GearCompatibilityRules.IsBootAllowed(body, candidate);
            if (allowed) compatible.Add(candidate);
        }

        if (compatible.Count == 0) return null;
        if (body?.Culture is { } culture) compatible = PreferCulture(compatible, culture);

        List<ItemObject> finalists = ClosestTier(compatible, body?.Tierf ?? 0f);
        int index = seed is { } value
            ? ((value * Balance.SeedFactor + Balance.SeedOffset) & int.MaxValue) % finalists.Count
            : MBRandom.RandomInt(finalists.Count);
        return finalists[index];
    }

    private static List<ItemObject> PreferCulture(List<ItemObject> items, BasicCultureObject culture)
    {
        List<ItemObject> sameCulture = [];
        for (int i = 0; i < items.Count; i++)
            if (items[i].Culture == culture) sameCulture.Add(items[i]);
        return sameCulture.Count > 0 ? sameCulture : items;
    }

    private static List<ItemObject> ClosestTier(List<ItemObject> items, float tier)
    {
        float closest = float.MaxValue;
        for (int i = 0; i < items.Count; i++) closest = Math.Min(closest, Math.Abs(items[i].Tierf - tier));

        List<ItemObject> finalists = [];
        for (int i = 0; i < items.Count; i++)
            if (Math.Abs(items[i].Tierf - tier) <= closest + Balance.TierBand) finalists.Add(items[i]);
        return finalists;
    }

    private static bool IsCivilianItem(ItemObject item) => item.IsCivilian;

    private static bool IsCivilianMaterial(ItemObject item) =>
        item.ArmorComponent?.MaterialType is ArmorComponent.ArmorMaterialTypes.Cloth or ArmorComponent.ArmorMaterialTypes.Leather;
}
