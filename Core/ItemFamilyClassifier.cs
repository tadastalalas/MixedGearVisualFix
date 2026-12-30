using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.ModuleManager;
using Path = System.IO.Path;

namespace MixedGearVisualFix.Core;

// Knows which armor mod an item comes from. Reads the item files of the installed armor mods, so new items need no update of this mod.
internal static class ItemFamilyClassifier
{
    private const string ItemFilePattern = "*.xml";
    private const string ItemsRootName = "Items";
    private const string ItemPath = ".//Item";
    private const string ItemIdAttribute = "id";

    // Looked for in the id, the name and the folder name of a module, upper and lower case are the same.
    private static readonly (string Token, ItemFamily Family)[] ModuleTokens =
    [
        ("EOE_Armoury", ItemFamily.EOE),
        ("Ben's Armory", ItemFamily.EOE),   // Ben's Ultimate Armory: fits and does not fit like EOE. TODO-MGVF: see ItemFamily.Bens
        ("Terra_Armarium", ItemFamily.Terra),
        ("Anno Domini Dark Ages", ItemFamily.Anno),
    ];

    private static readonly object Gate = new();
    private static Dictionary<string, ItemFamily>? _familyById;

    internal static ItemFamily GetFamily(ItemObject? item)
    {
        if (item == null || string.IsNullOrEmpty(item.StringId)) return ItemFamily.Vanilla;
        return GetMap().TryGetValue(item.StringId, out ItemFamily family) ? family : ItemFamily.Vanilla;
    }

    // Number of items per family, for the log.
    internal static string GetSummary()
    {
        int eoe = 0, terra = 0, anno = 0, bens = 0;
        foreach (ItemFamily family in GetMap().Values)
        {
            switch (family)
            {
                case ItemFamily.EOE: eoe++; break;
                case ItemFamily.Terra: terra++; break;
                case ItemFamily.Anno: anno++; break;
                case ItemFamily.Bens: bens++; break;
            }
        }

        return $"EOE {eoe}, Terra {terra}, Anno {anno}, Ben's {bens}";
    }

    private static Dictionary<string, ItemFamily> GetMap()
    {
        if (_familyById != null) return _familyById;
        lock (Gate)
        {
            return _familyById ??= BuildMap();
        }
    }

    private static Dictionary<string, ItemFamily> BuildMap()
    {
        Dictionary<string, ItemFamily> map = new(StringComparer.OrdinalIgnoreCase);
        foreach (string moduleName in Utilities.GetModulesNames())
        {
            ModuleInfo? info = ModuleHelper.GetModuleInfo(moduleName);
            if (info?.FolderPath != null && ResolveFamily(info) is { } family) ReadItems(info.FolderPath, family, map);
        }

        return map;
    }

    private static ItemFamily? ResolveFamily(ModuleInfo info)
    {
        string folderName = Path.GetFileName(info.FolderPath.TrimEnd('/', '\\'));
        foreach ((string token, ItemFamily family) in ModuleTokens)
            if (Contains(info.Id, token) || Contains(info.Name, token) || Contains(folderName, token)) return family;
        return null;
    }

    private static bool Contains(string? value, string token) =>
        value is { Length: > 0 } && Normalize(value).IndexOf(Normalize(token), StringComparison.OrdinalIgnoreCase) >= 0;

    // Mod names are written with ' or with the typographic apostrophe.
    private static string Normalize(string text) => text.Replace('\u2019', '\'');

    private static void ReadItems(string moduleFolder, ItemFamily family, Dictionary<string, ItemFamily> map)
    {
        string dataFolder = Path.Combine(moduleFolder, ModInfo.ModuleDataFolderName);
        if (!Directory.Exists(dataFolder)) return;

        foreach (string file in Directory.EnumerateFiles(dataFolder, ItemFilePattern, SearchOption.AllDirectories))
        {
            try
            {
                XmlDocument document = new();
                document.Load(file);
                if (document.DocumentElement is not { Name: ItemsRootName } root || root.SelectNodes(ItemPath) is not { } items) continue;

                foreach (XmlNode item in items)
                    if (item.Attributes?[ItemIdAttribute]?.Value is { Length: > 0 } id) map[id] = family;
            }
            catch (Exception ex) when (ex is XmlException or IOException)
            {
                // A broken file of another mod: its items count as vanilla.
                MgvfLog.Debug($"Skipped {file}: {ex.Message}");
            }
        }
    }
}
