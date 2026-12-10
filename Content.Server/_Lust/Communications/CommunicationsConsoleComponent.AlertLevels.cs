using Content.Shared.AlertLevel;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Server.Communications;

public sealed partial class CommunicationsConsoleComponent
{
    [DataField]
    public HashSet<ProtoId<AlertLevelPrototype>>? AllowedAlertLevels;

    [DataField]
    public bool ForceAlertLevelChanges;

    [DataField]
    public bool CanSelectAlertStation;

    [ViewVariables]
    public EntityUid? SelectedAlertStation;
}
