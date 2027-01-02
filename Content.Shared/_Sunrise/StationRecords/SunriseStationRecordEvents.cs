using Content.Shared.StationRecords;
using Robust.Shared.Serialization;

namespace Content.Shared._Sunrise.StationRecords;

[Serializable, NetSerializable]
public sealed class SaveStationRecord(GeneralStationRecord record, uint id, StationRecordDirty dirty = StationRecordDirty.None) : BoundUserInterfaceMessage // Lust edit - добавили dirty, чтобы сервер применял только изменённые поля формы.
{
    public readonly uint Id = id;
    public readonly GeneralStationRecord Record = record;

    // Lust edit start
    /// <summary>
    /// Поля, которые пользователь изменил в форме. Остальные сервер берёт из сохранённой записи.
    /// </summary>
    public readonly StationRecordDirty Dirty = dirty;
    // Lust edit end
}

[Serializable, NetSerializable]
public sealed class PrintStationRecord(uint id) : BoundUserInterfaceMessage
{
    public readonly uint Id = id;
}
