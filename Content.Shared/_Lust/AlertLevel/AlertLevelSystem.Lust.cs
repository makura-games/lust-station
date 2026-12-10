using System.Diagnostics.CodeAnalysis;
using Content.Shared.CCVar;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Shared.AlertLevel;

public sealed partial class AlertLevelSystem
{
    public bool CanSetAdditionalLevel(
        Entity<AlertLevelComponent?> station,
        ProtoId<AlertLevelPrototype> level,
        bool enabled,
        bool force = false)
    {
        if (!Resolve(station, ref station.Comp)
            || !_prototype.Resolve(level, out var prototype)
            || !prototype.IsAdditional
            || !station.Comp.AvailableAlertLevels.Contains(level)
            || station.Comp.ActiveAdditionalLevels.Contains(level) == enabled)
        {
            return false;
        }

        if (force)
            return true;

        return prototype.Selectable && !prototype.DisableSelection && CanChangeAlertLevel(station);
    }

    public bool TrySetAdditionalLevel(
        Entity<AlertLevelComponent?> station,
        ProtoId<AlertLevelPrototype> level,
        bool enabled,
        bool playSound = true,
        bool announce = true,
        bool force = false)
    {
        if (!CanSetAdditionalLevel(station, level, enabled, force)
            || !Resolve(station, ref station.Comp)
            || !_prototype.Resolve(level, out var prototype))
        {
            return false;
        }

        if (!force)
            StartAlertLevelCooldown(station);

        if (enabled)
            station.Comp.ActiveAdditionalLevels.Add(level);
        else
            station.Comp.ActiveAdditionalLevels.Remove(level);

        Dirty(station);

        var ev = new AdditionalAlertLevelChangedEvent(station, level, enabled);
        RaiseLocalEvent(ref ev);

        if (_net.IsClient)
            return true;

        var playDefault = false;
        if (enabled && playSound)
        {
            if (prototype.Sound != null)
                _audio.PlayGlobal(prototype.Sound, _station.GetInOwningStation(station), true);
            else
                playDefault = true;
        }

        if (!announce)
            return true;

        var message = enabled
            ? Loc.GetString(
                "alert-level-announcement",
                ("name", prototype.LocalizedName),
                ("announcement", AlertLevelAnnouncement(prototype)))
            : Loc.GetString("alert-level-additional-disabled-announcement", ("name", prototype.LocalizedName));

        _chat.DispatchStationAnnouncement(
            station,
            message,
            playDefaultSound: playDefault,
            colorOverride: prototype.Color,
            sender: MetaData(station.Owner).EntityName);

        return true;
    }

    public void StartAlertLevelCooldown(Entity<AlertLevelComponent?> station)
    {
        if (!Resolve(station, ref station.Comp))
            return;

        station.Comp.DelayedUntil = _timing.CurTime + TimeSpan.FromSeconds(_cfg.GetCVar(CCVars.GameAlertLevelChangeDelay));
        Dirty(station);
    }

    public bool IsLevelActive(Entity<AlertLevelComponent?> station, ProtoId<AlertLevelPrototype> level)
    {
        if (!Resolve(station, ref station.Comp, false))
            return false;

        return station.Comp.CurrentAlertLevel == level || station.Comp.ActiveAdditionalLevels.Contains(level);
    }

    public bool IsAnyLevelActive(Entity<AlertLevelComponent?> station, IEnumerable<ProtoId<AlertLevelPrototype>> levels)
    {
        foreach (var level in levels)
        {
            if (IsLevelActive(station, level))
                return true;
        }

        return false;
    }

    public List<ProtoId<AlertLevelPrototype>> GetActiveLevels(Entity<AlertLevelComponent?> station)
    {
        var result = new List<ProtoId<AlertLevelPrototype>>();
        if (!Resolve(station, ref station.Comp, false))
            return result;

        result.Add(station.Comp.CurrentAlertLevel);
        foreach (var level in station.Comp.AvailableAlertLevels)
        {
            if (station.Comp.ActiveAdditionalLevels.Contains(level))
                result.Add(level);
        }

        return result;
    }

    public bool TryGetVisualAlertLevel(
        Entity<AlertLevelComponent?> station,
        out ProtoId<AlertLevelPrototype> level,
        [NotNullWhen(true)] out AlertLevelPrototype? prototype)
    {
        level = default;
        prototype = null;

        if (!Resolve(station, ref station.Comp, false)
            || !_prototype.Resolve(station.Comp.CurrentAlertLevel, out prototype))
        {
            return false;
        }

        level = station.Comp.CurrentAlertLevel;
        foreach (var additional in station.Comp.ActiveAdditionalLevels)
        {
            if (!_prototype.Resolve(additional, out var candidate) || candidate.VisualPriority <= prototype.VisualPriority)
                continue;

            level = additional;
            prototype = candidate;
        }

        return true;
    }
}

[ByRefEvent]
public record struct AdditionalAlertLevelChangedEvent(
    EntityUid Station,
    ProtoId<AlertLevelPrototype> AlertLevel,
    bool Enabled);
