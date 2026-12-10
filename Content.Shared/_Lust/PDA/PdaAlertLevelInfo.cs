using Robust.Shared.Serialization;

namespace Content.Shared._Lust.PDA;

[Serializable, NetSerializable]
public readonly record struct PdaAlertLevelInfo(string Level, Color Color);
