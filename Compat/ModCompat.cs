using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using MixedGearVisualFix.Diagnostics;

namespace MixedGearVisualFix.Compat;

// Patches the mods that give equipment to heroes and troops. Every one of them is optional and is patched on its own: one that is missing or
// was changed never stops the others.
internal static class ModCompat
{
    private static readonly string[] AssemblyNames =
        ["LordsGear", "DressTheWanderer", "UniversalAutoEquipment", "BalancedTournamentArmor", "BanditMilitiasRedux", "CultureDiversityMod", "NoblesBuyStuff"];

    private static readonly List<string> Patched = [];

    internal static string Describe() => Patched.Count == 0 ? "none" : string.Join(", ", Patched);

    // Called once in SubModule.OnSubModuleLoad: a supported mod must be loaded before this one.
    internal static void TryApplyAll(Harmony harmony)
    {
        if (!IsAnyLoaded()) return;

        BalancedTournamentArmorCompat.TryApply(harmony);
        BanditMilitiasReduxCompat.TryApply(harmony);
        CultureDiversityModCompat.TryApply(harmony);
        DressTheWandererCompat.TryApply(harmony);
        LordsGearCompat.TryApply(harmony);
        NoblesBuyStuffCompat.TryApply(harmony);
        NoblesBuyStuffPurchaseCompat.TryApply(harmony);
        UniversalAutoEquipmentCompat.TryApply(harmony);
        UniversalAutoEquipmentStoreCompat.TryApply(harmony);
    }

    // Adds patchClass.Prefix and patchClass.Postfix, whichever it has, to the method. typeNames: the class in the newest version of the mod first, then its older names.
    internal static void TryPatch(Harmony harmony, string modName, Type patchClass, string methodName, params string[] typeNames)
    {
        try
        {
            Type? type = FindType(typeNames);
            if (type == null) return;   // not installed

            MethodInfo? method = AccessTools.Method(type, methodName);
            if (method == null)
            {
                MgvfLog.Warn($"{modName}: {type.FullName}.{methodName} was not found. Its equipment is not checked.");
                return;
            }

            harmony.Patch(method, prefix: FindPatch(patchClass, "Prefix"), postfix: FindPatch(patchClass, "Postfix"));
            if (!Patched.Contains(modName)) Patched.Add(modName);
        }
        catch (Exception ex)
        {
            MgvfLog.Error($"{modName}: the patch failed. Its equipment is not checked.", ex);
        }
    }

    private static HarmonyMethod? FindPatch(Type patchClass, string name) =>
        AccessTools.DeclaredMethod(patchClass, name) is { } patch ? new HarmonyMethod(patch) : null;

    internal static Type? FindType(params string[] typeNames)
    {
        for (int i = 0; i < typeNames.Length; i++)
            if (AccessTools.TypeByName(typeNames[i]) is { } type) return type;
        return null;
    }

    // Looking for a class in every loaded DLL is slow, so it is skipped when no supported mod is there.
    private static bool IsAnyLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
            if (Array.IndexOf(AssemblyNames, assemblies[i].GetName().Name) >= 0) return true;
        return false;
    }
}
