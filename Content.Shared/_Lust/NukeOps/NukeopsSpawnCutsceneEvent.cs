using Robust.Shared.Serialization;

namespace Content.Shared._Lust.NukeOps;

[Serializable, NetSerializable]
public sealed class NukeopsSpawnCutsceneEvent(
    NetEntity entity,
    string roleLabel,
    string roleName,
    string operationName,
    string title,
    string message) : EntityEventArgs
{
    public NetEntity Entity { get; } = entity;
    public string RoleLabel { get; } = roleLabel;
    public string RoleName { get; } = roleName;
    public string OperationName { get; } = operationName;
    public string Title { get; } = title;
    public string Message { get; } = message;
}
