using Content.Shared._Lust.PDA;
using Content.Shared.AlertLevel;
using Content.Shared.PDA;

#pragma warning disable IDE0130
namespace Content.Server.PDA;

public sealed partial class PdaSystem
{
    [Dependency] private AlertLevelSystem _alertLevel = default!;

    private void OnAdditionalAlertLevelChanged(ref AdditionalAlertLevelChangedEvent args)
    {
        UpdateAllPdaUisOnStation();
    }

    private void UpdateAdditionalAlertLevels(Entity<PdaComponent> pda, Entity<AlertLevelComponent> station)
    {
        if (_alertLevel.TryGetVisualAlertLevel(station.AsNullable(), out _, out var visual))
            pda.Comp.StationAlertColor = visual.Color;

        pda.Comp.StationAlertLevels.Clear();
        foreach (var level in _alertLevel.GetActiveLevels(station.AsNullable()))
        {
            if (_prototype.Resolve(level, out var prototype))
                pda.Comp.StationAlertLevels.Add(new PdaAlertLevelInfo(level.Id, prototype.Color));
        }
    }
}
