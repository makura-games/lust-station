using Content.Shared.AlertLevel;
using Content.Shared.Communications;
using Content.Shared.Popups;
using Content.Shared.Station.Components;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Server.Communications;

public sealed partial class CommunicationsConsoleSystem
{
    private void OnAlertConsoleOpened(EntityUid uid, CommunicationsConsoleComponent comp, BoundUIOpenedEvent args)
    {
        if (comp.CanSelectAlertStation)
            comp.SelectedAlertStation = ResolveAlertStation((uid, comp));

        UpdateCommsConsoleInterface(uid, comp);
    }

    private void OnAdditionalAlertLevelChanged(ref AdditionalAlertLevelChangedEvent args)
    {
        UpdateOpenAlertConsoles(args.Station);
    }

    private void UpdateOpenAlertConsoles(EntityUid station)
    {
        var query = EntityQueryEnumerator<CommunicationsConsoleComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (!_uiSystem.IsUiOpen(uid, CommunicationsConsoleUiKey.Key))
                continue;

            if (station == ResolveAlertStation((uid, comp)))
                UpdateCommsConsoleInterface(uid, comp);
        }
    }

    private void OnSetAdditionalAlertLevelMessage(
        EntityUid uid,
        CommunicationsConsoleComponent comp,
        CommunicationsConsoleSetAdditionalAlertLevelMessage message)
    {
        if (message.Actor is not { Valid: true } mob)
            return;

        if (!CanUse(mob, uid))
        {
            _popupSystem.PopupCursor(Loc.GetString("comms-console-permission-denied"), mob, PopupType.Medium);
            return;
        }

        if (TrySetAdditionalAlertLevel((uid, comp), message.Level, message.Enabled, message.Station))
            UpdateCommsConsoleInterface(uid, comp);
    }

    private void OnSelectAlertStationMessage(
        EntityUid uid,
        CommunicationsConsoleComponent comp,
        CommunicationsConsoleSelectAlertStationMessage message)
    {
        if (message.Actor is not { Valid: true } mob)
            return;

        if (!CanUse(mob, uid))
        {
            _popupSystem.PopupCursor(Loc.GetString("comms-console-permission-denied"), mob, PopupType.Medium);
            return;
        }

        if (!comp.CanSelectAlertStation || !TryGetEntity(message.Station, out var station) || !IsAlertStation(station.Value))
            return;

        comp.SelectedAlertStation = station;
        UpdateCommsConsoleInterface(uid, comp);
    }

    private bool IsAlertStation(EntityUid station)
    {
        return HasComp<StationDataComponent>(station)
               && TryComp<AlertLevelComponent>(station, out var alert)
               && alert.AvailableAlertLevels.Count > 0;
    }

    private EntityUid? ResolveAlertStation(Entity<CommunicationsConsoleComponent> console)
    {
        if (!console.Comp.CanSelectAlertStation)
            return _stationSystem.GetOwningStation(console) is { } owning && IsAlertStation(owning) ? owning : null;

        if (console.Comp.SelectedAlertStation is { } selected && IsAlertStation(selected))
            return selected;

        if (_stationSystem.GetOwningStation(console) is { } fallback && IsAlertStation(fallback))
            return fallback;

        var query = EntityQueryEnumerator<StationDataComponent>();
        while (query.MoveNext(out var station, out _))
        {
            if (IsAlertStation(station))
                return station;
        }

        return null;
    }

    private bool IsExpectedAlertStation(Entity<CommunicationsConsoleComponent> console, NetEntity? expected)
    {
        if (expected == null)
            return true;

        return TryGetEntity(expected, out var station) && station == ResolveAlertStation(console);
    }

    public static bool IsAlertLevelAllowed(CommunicationsConsoleComponent comp, ProtoId<AlertLevelPrototype> level, AlertLevelPrototype prototype)
    {
        return comp.AllowedAlertLevels?.Contains(level) ?? prototype.Selectable;
    }

    private bool CanSetPrimaryAlertLevel(Entity<CommunicationsConsoleComponent> console, ProtoId<AlertLevelPrototype> level)
    {
        if (ResolveAlertStation(console) is not { } station
            || !TryComp<AlertLevelComponent>(station, out var alert)
            || !ProtoMan.Resolve(level, out var prototype)
            || prototype.IsAdditional
            || !alert.AvailableAlertLevels.Contains(level)
            || !IsAlertLevelAllowed(console.Comp, level, prototype)
            || alert.CurrentAlertLevel == level)
        {
            return false;
        }

        if (console.Comp.ForceAlertLevelChanges)
            return alert.DelayedUntil == null;

        return prototype.Selectable && _alertLevelSystem.CanChangeAlertLevel((station, alert));
    }

    private bool TrySetPrimaryAlertLevel(
        Entity<CommunicationsConsoleComponent> console,
        ProtoId<AlertLevelPrototype> level,
        NetEntity? expectedStation)
    {
        if (!IsExpectedAlertStation(console, expectedStation)
            || !CanSetPrimaryAlertLevel(console, level)
            || ResolveAlertStation(console) is not { } station)
        {
            return false;
        }

        var force = console.Comp.ForceAlertLevelChanges;
        _alertLevelSystem.SetLevel(station, level, force: force);

        if (force)
        {
            _alertLevelSystem.StartAlertLevelCooldown(station);
            UpdateOpenAlertConsoles(station);
        }

        return true;
    }

    private bool CanSetAdditionalAlertLevel(
        Entity<CommunicationsConsoleComponent> console,
        ProtoId<AlertLevelPrototype> level,
        bool enabled)
    {
        if (ResolveAlertStation(console) is not { } station
            || !TryComp<AlertLevelComponent>(station, out var alert)
            || !ProtoMan.Resolve(level, out var prototype)
            || !prototype.IsAdditional
            || !IsAlertLevelAllowed(console.Comp, level, prototype))
        {
            return false;
        }

        var force = console.Comp.ForceAlertLevelChanges;
        if (force && alert.DelayedUntil != null)
            return false;

        return _alertLevelSystem.CanSetAdditionalLevel((station, alert), level, enabled, force);
    }

    private bool TrySetAdditionalAlertLevel(
        Entity<CommunicationsConsoleComponent> console,
        ProtoId<AlertLevelPrototype> level,
        bool enabled,
        NetEntity? expectedStation)
    {
        if (!IsExpectedAlertStation(console, expectedStation)
            || !CanSetAdditionalAlertLevel(console, level, enabled)
            || ResolveAlertStation(console) is not { } station)
        {
            return false;
        }

        var force = console.Comp.ForceAlertLevelChanges;
        if (!_alertLevelSystem.TrySetAdditionalLevel(station, level, enabled, force: force))
            return false;

        if (force)
        {
            _alertLevelSystem.StartAlertLevelCooldown(station);
            UpdateOpenAlertConsoles(station);
        }

        return true;
    }

    private void FillAlertLevelState(Entity<CommunicationsConsoleComponent> console, CommunicationsConsoleInterfaceState state)
    {
        var station = ResolveAlertStation(console);

        if (console.Comp.CanSelectAlertStation)
        {
            var stations = EntityQueryEnumerator<StationDataComponent>();
            while (stations.MoveNext(out var uid, out _))
            {
                if (IsAlertStation(uid))
                    state.AlertStations.Add(new CommunicationsConsoleAlertStation(GetNetEntity(uid), MetaData(uid).EntityName));
            }

            state.SelectedAlertStation = station == null ? null : GetNetEntity(station.Value);
        }

        if (station is not { } stationUid || !TryComp<AlertLevelComponent>(stationUid, out var alert))
            return;

        state.CurrentAlertLevel = alert.CurrentAlertLevel;
        state.AlertLevelSelectable = console.Comp.ForceAlertLevelChanges
            ? alert.DelayedUntil == null
            : _alertLevelSystem.CanChangeAlertLevel((stationUid, alert));

        var levels = new List<ProtoId<AlertLevelPrototype>>();
        foreach (var levelId in alert.AvailableAlertLevels)
        {
            if (!ProtoMan.Resolve(levelId, out var prototype) || !IsAlertLevelAllowed(console.Comp, levelId, prototype))
                continue;

            if (!prototype.IsAdditional)
            {
                levels.Add(levelId);
                continue;
            }

            var enabled = alert.ActiveAdditionalLevels.Contains(levelId);
            state.AdditionalAlertLevels.Add(new CommunicationsConsoleAdditionalAlertLevel(
                levelId,
                enabled,
                CanSetAdditionalAlertLevel(console, levelId, !enabled)));
        }

        state.AlertLevels = levels.Count > 0 ? levels : null;
    }
}
