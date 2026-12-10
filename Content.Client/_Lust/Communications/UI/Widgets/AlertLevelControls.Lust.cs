namespace Content.Client.Communications.UI.Widgets;

public sealed partial class AlertLevelControls
{
    public void DisableControls()
    {
        AlertLevelSelector.Disabled = true;
        ConfirmAlertLevelButton.Disabled = true;
    }
}
