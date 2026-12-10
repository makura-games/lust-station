using System.Linq;
using System.Threading;
using Content.Shared.Access.Components;
using Content.Shared.AlertLevel;
using Content.Shared.Station.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;
using Timer = Robust.Shared.Timing.Timer;

#pragma warning disable IDE0130
namespace Content.Server._Sunrise.ExtendedAccess;

public sealed partial class ExtendedAccessSystem
{
    private readonly Dictionary<EntityUid, ProtoId<AlertLevelPrototype>> _appliedPrimary = new();
    private readonly Dictionary<EntityUid, HashSet<ProtoId<AlertLevelPrototype>>> _grantedAdditional = new();
    private readonly Dictionary<(EntityUid Station, ProtoId<AlertLevelPrototype> Level), CancellationTokenSource> _additionalTokens = new();

    private void OnAdditionalAlertLevelChanged(ref AdditionalAlertLevelChangedEvent ev)
    {
        if (!TryComp<AlertLevelComponent>(ev.Station, out var alert)
            || !ProtoMan.Resolve(ev.AlertLevel, out var level))
        {
            return;
        }

        var key = (ev.Station, ev.AlertLevel);
        CancelAdditionalTimer(key);

        if (!ev.Enabled)
        {
            if (_grantedAdditional.TryGetValue(ev.Station, out var granted))
                granted.Remove(ev.AlertLevel);

            ApplyAccess((ev.Station, alert), GetAppliedPrimary((ev.Station, alert)));

            return;
        }

        if (level.ExtendedAccessOptions is not { } options)
            return;

        var tokenSource = new CancellationTokenSource();
        _additionalTokens[key] = tokenSource;

        var station = ev.Station;
        var levelId = ev.AlertLevel;
        Timer.Spawn(options.Delay, () => AfterAdditionalDelay((station, alert), levelId), tokenSource.Token);

        if (options.Announcement == null)
            return;

        var message = Loc.GetString(options.Announcement.Value, ("time", options.Delay.TotalSeconds));
        _chat.DispatchStationAnnouncement(ev.Station,
            message,
            colorOverride: Color.Yellow,
            sender: Loc.GetString("access-system-sender"));
    }

    private void AfterAdditionalDelay(Entity<AlertLevelComponent> station, ProtoId<AlertLevelPrototype> level)
    {
        _additionalTokens.Remove((station, level));

        if (TerminatingOrDeleted(station) || !station.Comp.ActiveAdditionalLevels.Contains(level))
            return;

        _grantedAdditional.GetOrNew(station).Add(level);

        _chat.DispatchStationAnnouncement(station,
            Loc.GetString("access-system-accesses-established"),
            colorOverride: Color.Yellow,
            sender: Loc.GetString("access-system-sender"));

        ApplyAccess(station, GetAppliedPrimary(station));
    }

    private ProtoId<AlertLevelPrototype> GetAppliedPrimary(Entity<AlertLevelComponent> station)
    {
        return _appliedPrimary.TryGetValue(station, out var primary) ? primary : station.Comp.CurrentAlertLevel;
    }

    private void ApplyAccess(Entity<AlertLevelComponent> station, ProtoId<AlertLevelPrototype> primary)
    {
        var activeLevels = new List<string> { primary.Id.ToLowerInvariant() };

        if (_grantedAdditional.TryGetValue(station, out var granted))
        {
            foreach (var level in granted)
            {
                if (!station.Comp.ActiveAdditionalLevels.Contains(level))
                    continue;

                activeLevels.Add(level.Id.ToLowerInvariant());
            }
        }

        var query = EntityQueryEnumerator<AccessReaderComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var reader, out var xform))
        {
            if (CompOrNull<StationMemberComponent>(xform.GridUid)?.Station != station.Owner)
                continue;

            if (reader.AlertAccesses.Count == 0)
                continue;

            _accessReader.UpdateAccess((uid, reader), activeLevels[0], activeLevels);
        }
    }

    private void CancelAdditionalTimer((EntityUid Station, ProtoId<AlertLevelPrototype> Level) key)
    {
        if (!_additionalTokens.Remove(key, out var tokenSource))
            return;

        tokenSource.Cancel();
    }

    private void OnAlertStationTerminating(Entity<AlertLevelComponent> ent, ref EntityTerminatingEvent args)
    {
        _appliedPrimary.Remove(ent);
        _grantedAdditional.Remove(ent);

        foreach (var key in _additionalTokens.Keys.Where(k => k.Station == ent.Owner).ToList())
        {
            CancelAdditionalTimer(key);
        }
    }

    private void RoundCleanup()
    {
        RecreateToken();

        foreach (var tokenSource in _additionalTokens.Values)
        {
            tokenSource.Cancel();
        }

        _additionalTokens.Clear();
        _appliedPrimary.Clear();
        _grantedAdditional.Clear();
    }
}
