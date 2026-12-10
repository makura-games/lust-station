using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

#pragma warning disable IDE0130
namespace Content.Shared.AlertLevel;

public sealed partial class AlertLevelComponent
{
    [ViewVariables, AutoNetworkedField]
    public HashSet<ProtoId<AlertLevelPrototype>> ActiveAdditionalLevels = new();
}
