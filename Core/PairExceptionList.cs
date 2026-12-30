using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using MixedGearVisualFix.Diagnostics;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Core;

// MGVF-FEATURE: players ban or allow single pairs in ModuleData\pair_exceptions.xml | gate: always
internal static class PairExceptionList
{
    private const string BanElement = "Ban";
    private const string AllowElement = "Allow";

    private static readonly object Gate = new();
    private static List<PairRule> _allows = [];
    private static List<PairRule>? _bans;

    // Ban always beats Allow.
    internal static PairVerdict GetVerdict(ItemObject? body, ItemObject item)
    {
        EnsureLoaded();
        if (HasMatch(_bans!, body, item)) return PairVerdict.Ban;
        return HasMatch(_allows, body, item) ? PairVerdict.Allow : PairVerdict.None;
    }

    private static bool HasMatch(List<PairRule> rules, ItemObject? body, ItemObject item)
    {
        for (int i = 0; i < rules.Count; i++)
            if (rules[i].Matches(body, item)) return true;
        return false;
    }

    private static void EnsureLoaded()
    {
        if (_bans != null) return;
        lock (Gate)
        {
            if (_bans != null) return;

            List<PairRule> bans = [];
            List<PairRule> allows = [];
            try
            {
                ReadRules(bans, allows);
            }
            catch (Exception ex) when (ex is XmlException or IOException)
            {
                MgvfLog.Warn(ModInfo.PairExceptionsFileName + " could not be read. Only the built-in rules are used. Reason: " + ex.Message);
            }

            _allows = allows;
            _bans = bans;   // last, because it means "loaded"
        }
    }

    private static void ReadRules(List<PairRule> bans, List<PairRule> allows)
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ModuleDataFolderName, ModInfo.PairExceptionsFileName);
        if (!File.Exists(path)) return;

        XmlDocument document = new();
        document.Load(path);
        if (document.DocumentElement == null) return;

        foreach (XmlNode node in document.DocumentElement.ChildNodes)
        {
            if (node.NodeType != XmlNodeType.Element) continue;
            PairRule rule = new(node);
            if (rule.IsEmpty) continue;
            if (node.Name == BanElement) bans.Add(rule);
            else if (node.Name == AllowElement) allows.Add(rule);
        }
    }
}
