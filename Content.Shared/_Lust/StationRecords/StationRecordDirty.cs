using Robust.Shared.Serialization;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Content.Shared.StationRecords;

/// <summary>
/// Поля станционной записи, которые пользователь изменил в общей форме.
/// Сервер применяет из присланной записи только отмеченные поля,
/// остальные берёт из актуальной сохранённой записи.
/// </summary>
[Serializable, NetSerializable]
[Flags]
public enum StationRecordDirty
{
    None = 0,
    Name = 1 << 0,
    Age = 1 << 1,
    Gender = 1 << 2,
    Species = 1 << 3,
    Job = 1 << 4,
    Fingerprint = 1 << 5,
    Dna = 1 << 6,
    Personality = 1 << 7,
    Region = 1 << 8,
    PlanetOrColony = 1 << 9,
    Address = 1 << 10,
    DistinguishingFeatures = 1 << 11,
    Education = 1 << 12,
    WorkExperience = 1 << 13,
    MaritalStatus = 1 << 14,
    CloseRelatives = 1 << 15,
    EmergencyContact = 1 << 16,
}
