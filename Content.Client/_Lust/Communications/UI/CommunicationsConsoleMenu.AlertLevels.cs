using Content.Shared.AlertLevel;
using Content.Shared.Communications;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Client.Communications.UI;

public sealed partial class CommunicationsConsoleMenu
{
    public event Action<ProtoId<AlertLevelPrototype>, bool>? OnAdditionalAlertLevelChanged;
    public event Action<NetEntity>? OnAlertStationSelected;

    private void InitializeLustAlertControls()
    {
        AdditionalAlertLevelControls.OnAdditionalLevelChanged += (level, enabled) => OnAdditionalAlertLevelChanged?.Invoke(level, enabled);
        AdditionalAlertLevelControls.OnStationSelected += station => OnAlertStationSelected?.Invoke(station);
    }

    public void UpdateLustState(CommunicationsConsoleInterfaceState state, bool hasAccess)
    {
        AdditionalAlertPanel.Visible = state.AlertStations.Count > 0 || state.AdditionalAlertLevels.Count > 0;
        AdditionalAlertLevelControls.UpdateState(state, hasAccess);
    }

    public void DisableAlertLevelControls()
    {
        AlertLevelControls.DisableControls();
        AdditionalAlertLevelControls.DisableControls();
    }
}
