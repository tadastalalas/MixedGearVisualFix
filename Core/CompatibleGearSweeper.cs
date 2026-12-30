using System.Collections.Generic;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Core;

// Replaces gloves and boots that do not fit the body armor. The body armor itself is never touched.
internal static class CompatibleGearSweeper
{
    internal static void SweepHero(Hero? hero) => SweepEquipment(hero?.BattleEquipment);

    internal static void SweepCharacter(CharacterObject? character)
    {
        if (character == null) return;
        SweepAll(character.BattleEquipments);
        SweepAll(character.CivilianEquipments);
    }

    internal static void SweepEquipment(Equipment? equipment)
    {
        if (equipment == null) return;
        ItemObject? body = equipment[EquipmentIndex.Body].Item;
        if (HasBadGloves(equipment, body)) Replace(equipment, EquipmentIndex.Gloves, body, CompatibleReplacementProvider.GetReplacementGlove(body, equipment.IsCivilian));
        if (HasBadBoots(equipment, body)) Replace(equipment, EquipmentIndex.Leg, body, CompatibleReplacementProvider.GetReplacementBoot(body, equipment.IsCivilian));
    }

    // Clothes of Culture Diversity Mod: gloves are taken off, boots are replaced by cloth or leather ones.
    internal static void SweepCivilianClothes(Equipment? equipment, int? seed)
    {
        if (equipment == null) return;
        ItemObject? body = equipment[EquipmentIndex.Body].Item;
        if (HasBadGloves(equipment, body)) Replace(equipment, EquipmentIndex.Gloves, body, null);
        if (HasBadBoots(equipment, body)) Replace(equipment, EquipmentIndex.Leg, body, CompatibleReplacementProvider.GetReplacementCivilianBoot(body, seed));
    }

    internal static bool HasMismatch(Equipment equipment)
    {
        ItemObject? body = equipment[EquipmentIndex.Body].Item;
        return HasBadGloves(equipment, body) || HasBadBoots(equipment, body);
    }

    private static void SweepAll(IEnumerable<Equipment>? equipments)
    {
        if (equipments == null) return;
        foreach (Equipment equipment in equipments) SweepEquipment(equipment);
    }

    private static bool HasBadGloves(Equipment equipment, ItemObject? body) =>
        equipment[EquipmentIndex.Gloves].Item is { ItemType: ItemObject.ItemTypeEnum.HandArmor } gloves && !GearCompatibilityRules.IsGloveAllowed(body, gloves);

    private static bool HasBadBoots(Equipment equipment, ItemObject? body) =>
        equipment[EquipmentIndex.Leg].Item is { ItemType: ItemObject.ItemTypeEnum.LegArmor } boots && !GearCompatibilityRules.IsBootAllowed(body, boots);

    private static void Replace(Equipment equipment, EquipmentIndex slot, ItemObject? body, ItemObject? replacement)
    {
        if (ModSettings.LoggingEnabled) MgvfLog.Debug($"{slot}: {equipment[slot].Item?.StringId} -> {replacement?.StringId ?? "nothing"} (body armor: {body?.StringId ?? "none"})");
        equipment[slot] = replacement != null ? new EquipmentElement(replacement) : EquipmentElement.Invalid;
    }
}
