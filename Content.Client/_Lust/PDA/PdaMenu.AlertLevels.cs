using Content.Shared.AlertLevel;
using Content.Shared.PDA;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

#pragma warning disable IDE0130
namespace Content.Client.PDA;

public sealed partial class PdaMenu
{
    private string _alertLevelMarkup = Loc.GetString("comp-pda-ui-unknown");

    private void UpdateAlertLevelText(PdaIdInfoText info)
    {
        if (info.StationAlertLevels is not { Count: > 0 } levels)
        {
            (_alertLevel, _, _instructions) = _alert.AlertLevelData(info.StationAlertLevel);
            _alertLevelMarkup = _alertLevel;
            return;
        }

        var names = new List<string>(levels.Count);
        var markup = new List<string>(levels.Count);
        var instructions = new List<string>(levels.Count);
        foreach (var level in levels)
        {
            var (name, _, levelInstructions) = _alert.AlertLevelData(new ProtoId<AlertLevelPrototype>(level.Level));
            names.Add(name);
            markup.Add($"[color={level.Color.ToHex()}]{FormattedMessage.EscapeText(name)}[/color]");
            instructions.Add(levelInstructions);
        }

        _alertLevel = string.Join(", ", names);
        _alertLevelMarkup = string.Join(", ", markup);
        _instructions = string.Join("\n", instructions);
    }
}
