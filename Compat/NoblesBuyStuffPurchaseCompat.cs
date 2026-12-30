using System;
using System.Reflection;
using HarmonyLib;
using MixedGearVisualFix.Core;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: NoblesBuyStuff: nobles do not buy civilian gloves and boots that would be taken away again | gate: always | Prefix: before the noble pays
// Without this, a noble whose body armor has no fitting civilian piece would pay for a new one at every visit.
internal static class NoblesBuyStuffPurchaseCompat
{
    private const string DecisionTypeName = "NoblesBuyStuff.Models.UpgradeDecision";

    private static PropertyInfo? _isCivilian;
    private static PropertyInfo? _item;

    internal static void TryApply(Harmony harmony)
    {
        Type? decision = ModCompat.FindType(DecisionTypeName);
        if (decision == null) return;

        _isCivilian = AccessTools.Property(decision, "IsCivilian");
        _item = AccessTools.Property(decision, "Item");
        if (_isCivilian == null || _item == null)
        {
            MgvfLog.Warn($"{NoblesBuyStuffCompat.ModName}: {DecisionTypeName} has changed. Nobles may buy civilian gloves and boots that do not fit.");
            return;
        }

        ModCompat.TryPatch(harmony, NoblesBuyStuffCompat.ModName, typeof(NoblesBuyStuffPurchaseCompat), "TryBuyAndEquip", "NoblesBuyStuff.Core.TownTransactionService");
    }

    private static bool Prefix(Hero hero, object decision, ref bool __result)
    {
        if (decision == null || hero?.CivilianEquipment is not { } clothes) return true;
        if (_isCivilian?.GetValue(decision) is not true || _item?.GetValue(decision) is not ItemObject item) return true;
        if (CompatibleReplacementProvider.IsCivilianPieceUsable(clothes[EquipmentIndex.Body].Item, item)) return true;

        __result = false;   // nothing was bought
        return false;
    }
}
