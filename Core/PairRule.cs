using System;
using System.Collections.Generic;
using System.Xml;
using TaleWorlds.Core;

namespace MixedGearVisualFix.Core;

// One <Ban> or <Allow> of pair_exceptions.xml. The attribute names are used by players: never rename them.
internal sealed class PairRule
{
    private readonly HashSet<string> _itemIds;
    private readonly HashSet<string> _itemMeshes;
    private readonly HashSet<string> _bodyIds;
    private readonly HashSet<string> _bodyMeshes;

    internal PairRule(XmlNode node)
    {
        _itemIds = ReadList(node, "item", "items");
        _itemMeshes = ReadList(node, "itemMesh", "itemMeshes");
        _bodyIds = ReadList(node, "body", "bodies");
        _bodyMeshes = ReadList(node, "bodyMesh", "bodyMeshes");
    }

    // Such a rule would match everything.
    internal bool IsEmpty => _itemIds.Count == 0 && _itemMeshes.Count == 0 && _bodyIds.Count == 0 && _bodyMeshes.Count == 0;

    // No item side = every glove and boot. No body side = every body armor, also none at all.
    internal bool Matches(ItemObject? body, ItemObject item) =>
        (_itemIds.Count == 0 && _itemMeshes.Count == 0 || IsListed(item, _itemIds, _itemMeshes))
        && (_bodyIds.Count == 0 && _bodyMeshes.Count == 0 || body != null && IsListed(body, _bodyIds, _bodyMeshes));

    private static bool IsListed(ItemObject item, HashSet<string> ids, HashSet<string> meshes) =>
        !string.IsNullOrEmpty(item.StringId) && ids.Contains(item.StringId) || !string.IsNullOrEmpty(item.MultiMeshName) && meshes.Contains(item.MultiMeshName);

    private static HashSet<string> ReadList(XmlNode node, string attribute, string pluralAttribute)
    {
        HashSet<string> values = new(StringComparer.OrdinalIgnoreCase);
        AddValues(values, node.Attributes?[attribute]?.Value);
        AddValues(values, node.Attributes?[pluralAttribute]?.Value);
        return values;
    }

    private static void AddValues(HashSet<string> values, string? list)
    {
        if (string.IsNullOrEmpty(list)) return;
        foreach (string part in list!.Split(','))
            if (part.Trim() is { Length: > 0 } value) values.Add(value);
    }
}
