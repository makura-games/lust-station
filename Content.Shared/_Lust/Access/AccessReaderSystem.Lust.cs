using System.Linq;
using Content.Shared.Access.Components;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Shared.Access.Systems;

public sealed partial class AccessReaderSystem
{
    public void UpdateAccess(
        Entity<AccessReaderComponent> ent,
        string primaryLevel,
        IReadOnlyCollection<string> activeLevels)
    {
        // GetValueOrDefault даёт пустой ProtoId вместо null и ломает доступ шлюзов
        ent.Comp.Group = null;
        if (ent.Comp.AlertAccesses.TryGetValue(primaryLevel, out var primaryGroup))
            ent.Comp.Group = primaryGroup;
        ent.Comp.AdditionalGroups.Clear();

        foreach (var level in activeLevels)
        {
            if (!ent.Comp.AlertAccesses.TryGetValue(level, out var group) || group == ent.Comp.Group)
                continue;

            ent.Comp.AdditionalGroups.Add(group);
        }

        Dirty(ent);
    }

    private bool IsAccessAllowedByAlertGroups(ICollection<ProtoId<AccessLevelPrototype>> access, AccessReaderComponent reader)
    {
        if (reader.DenyTags.Overlaps(access))
            return false;

        if (IsGroupAllowed(reader.Group, access))
            return true;

        foreach (var group in reader.AdditionalGroups)
        {
            if (IsGroupAllowed(group, access))
                return true;
        }

        return false;
    }

    private bool IsGroupAllowed(ProtoId<AccessGroupPrototype>? group, ICollection<ProtoId<AccessLevelPrototype>> access)
    {
        return ProtoMan.TryIndex(group, out var accessTags)
               && accessTags.Tags.Count > 0
               && accessTags.Tags.Any(access.Contains);
    }
}
