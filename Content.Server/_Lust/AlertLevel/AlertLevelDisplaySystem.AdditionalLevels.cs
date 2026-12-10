using Content.Shared.AlertLevel;

#pragma warning disable IDE0130
namespace Content.Server.AlertLevel;

public sealed partial class AlertLevelDisplaySystem
{
    [Dependency] private AlertLevelSystem _alertLevel = default!;

    private void OnAdditionalAlertChanged(ref AdditionalAlertLevelChangedEvent args)
    {
        UpdateDisplays(args.Station);
    }

    private void UpdateDisplays(EntityUid station)
    {
        if (!_alertLevel.TryGetVisualAlertLevel(station, out var level, out _))
            return;

        var query = EntityQueryEnumerator<AlertLevelDisplayComponent, AppearanceComponent>();
        while (query.MoveNext(out var uid, out _, out var appearance))
        {
            if (_stationSystem.GetOwningStation(uid) != station)
                continue;

            _appearance.SetData(uid, AlertLevelDisplay.CurrentLevel, level, appearance);
        }
    }
}
