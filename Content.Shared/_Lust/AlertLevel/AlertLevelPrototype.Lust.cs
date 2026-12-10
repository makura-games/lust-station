#pragma warning disable IDE0130
namespace Content.Shared.AlertLevel;

public sealed partial class AlertLevelPrototype
{
    [DataField]
    public bool IsAdditional;

    [DataField]
    public int VisualPriority;
}
