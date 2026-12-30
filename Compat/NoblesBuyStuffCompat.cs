using HarmonyLib;
using MixedGearVisualFix.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: NoblesBuyStuff: matching gloves and boots after a noble went shopping, battle and civilian | gate: always | Postfix: the whole visit (selling and buying) is finished
internal static class NoblesBuyStuffCompat
{
    internal const string ModName = "NoblesBuyStuff";

    internal static void TryApply(Harmony harmony) =>
        ModCompat.TryPatch(harmony, ModName, typeof(NoblesBuyStuffCompat), "ExecuteInternal", "NoblesBuyStuff.Core.UpgradeService");

    private static void Prefix(Hero hero, out Equipment? __state) => __state = hero?.CivilianEquipment?.Clone();

    private static void Postfix(Hero hero, Equipment? __state)
    {
        CompatibleGearSweeper.SweepHero(hero);

        // Buying civilian clothes is off by default. Clothes that this visit did not change are left alone, they may come from the player.
        Equipment? clothes = hero?.CivilianEquipment;
        if (clothes == null || __state == null) return;
        if (IsChanged(EquipmentIndex.Body) || IsChanged(EquipmentIndex.Gloves) || IsChanged(EquipmentIndex.Leg)) CompatibleGearSweeper.SweepEquipment(clothes);

        bool IsChanged(EquipmentIndex slot) => clothes[slot].Item != __state[slot].Item;
    }
}
