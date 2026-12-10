using Content.Shared.AlertLevel;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

#pragma warning disable IDE0130
namespace Content.Shared.Communications;

public sealed partial class CommunicationsConsoleInterfaceState
{
    public ProtoId<AlertLevelPrototype>? CurrentAlertLevel;
    public List<ProtoId<AlertLevelPrototype>>? AlertLevels;
    public bool AlertLevelSelectable;
    public List<CommunicationsConsoleAdditionalAlertLevel> AdditionalAlertLevels = new();
    public List<CommunicationsConsoleAlertStation> AlertStations = new();
    public NetEntity? SelectedAlertStation;
}

[Serializable, NetSerializable]
public readonly record struct CommunicationsConsoleAdditionalAlertLevel(
    ProtoId<AlertLevelPrototype> Level,
    bool Enabled,
    bool CanChange);

[Serializable, NetSerializable]
public readonly record struct CommunicationsConsoleAlertStation(NetEntity Station, string Name);

[Serializable, NetSerializable]
public sealed class CommunicationsConsoleSetAdditionalAlertLevelMessage(
    ProtoId<AlertLevelPrototype> level,
    bool enabled,
    NetEntity? station) : BoundUserInterfaceMessage
{
    public ProtoId<AlertLevelPrototype> Level = level;
    public bool Enabled = enabled;
    public NetEntity? Station = station;
}

[Serializable, NetSerializable]
public sealed class CommunicationsConsoleSelectAlertStationMessage(NetEntity station) : BoundUserInterfaceMessage
{
    public NetEntity Station = station;
}
