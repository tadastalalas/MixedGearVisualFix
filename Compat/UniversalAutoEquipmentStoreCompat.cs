using System;
using System.Collections.Generic;
using HarmonyLib;
using MixedGearVisualFix.Core;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Compat;

// MGVF-FEATURE: Universal Auto Equipment: matching gloves and boots for the troops of a loaded save | gate: always | Postfix: Deserialize has read all sets of the save
// Newer versions (checked: 1.3.8) keep equipment sets of their own for every party: party id -> troop id -> sets. The troop itself is not changed any more.
internal static class UniversalAutoEquipmentStoreCompat
{
    private const string StoreTypeName = "UniversalAutoEquipment.PartyEquipmentStore";
    private const string SetsFieldName = "_store";

    private static Dictionary<string, Dictionary<string, List<Equipment>>>? _sets;

    // False: an older version without sets per party.
    internal static bool HasStore { get; private set; }

    internal static void TryApply(Harmony harmony)
    {
        Type? store = ModCompat.FindType(StoreTypeName);
        if (store == null) return;

        HasStore = true;
        _sets = AccessTools.Field(store, SetsFieldName)?.GetValue(null) as Dictionary<string, Dictionary<string, List<Equipment>>>;
        if (_sets == null)
        {
            MgvfLog.Warn($"{UniversalAutoEquipmentCompat.ModName}: {StoreTypeName}.{SetsFieldName} was not found. Its equipment is not checked.");
            return;
        }

        ModCompat.TryPatch(harmony, UniversalAutoEquipmentCompat.ModName, typeof(UniversalAutoEquipmentStoreCompat), "Deserialize", StoreTypeName);
    }

    internal static void SweepTroop(string? partyId, string troopId)
    {
        if (partyId == null || _sets == null || !_sets.TryGetValue(partyId, out Dictionary<string, List<Equipment>> troops)) return;
        if (troops.TryGetValue(troopId, out List<Equipment> sets)) SweepSets(sets);
    }

    private static void Postfix()
    {
        if (_sets == null) return;
        foreach (Dictionary<string, List<Equipment>> troops in _sets.Values)
            foreach (List<Equipment> sets in troops.Values) SweepSets(sets);
    }

    private static void SweepSets(List<Equipment>? sets)
    {
        if (sets == null) return;
        for (int i = 0; i < sets.Count; i++) CompatibleGearSweeper.SweepEquipment(sets[i]);
    }
}
