using Content.Shared.Access.Systems;
using Content.Shared.AlertLevel;
using Content.Shared.Communications;
using Robust.Client.Player;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Client.Communications.UI;

public sealed partial class CommunicationsConsoleBoundUserInterface
{
    [Dependency] private IPlayerManager _player = default!;

    private NetEntity? _alertStation;

    private bool HasAccess()
    {
        return _player.LocalEntity is { } player && EntMan.System<AccessReaderSystem>().IsAllowed(player, Owner);
    }

    private void AdditionalAlertLevelChanged(ProtoId<AlertLevelPrototype> level, bool enabled)
    {
        if (!HasAccess())
            return;

        SendMessage(new CommunicationsConsoleSetAdditionalAlertLevelMessage(level, enabled, _alertStation));
    }

    private void AlertStationSelected(NetEntity station)
    {
        if (!HasAccess() || _menu == null)
            return;

        _menu.DisableAlertLevelControls();
        SendMessage(new CommunicationsConsoleSelectAlertStationMessage(station));
    }
}
