using Content.Shared._Lust.Preferences;
using Content.Shared.Database;
using Content.Shared.Humanoid.Prototypes;
using Content.Shared.StationRecords;
using Robust.Shared.Utility;

#pragma warning disable IDE0130
namespace Content.Server.StationRecords;

/// <summary>
/// Расширение системы печати информации в консоли станционного учёта о человеке
/// </summary>
public sealed partial class GeneralStationRecordConsoleSystem
{
    /// <summary>
    /// Полная подготовка записи перед сохранением общей формы:
    /// применяет только поля, которые пользователь изменил, санитизирует
    /// и возвращает null для отсутствующих.
    /// </summary>
    internal GeneralStationRecord PrepareRecordForSave(
        GeneralStationRecord incoming,
        GeneralStationRecord stored,
        StationRecordDirty dirty)
    {
        var portfolio = new PortfolioProfile(stored.HumanoidProfile?.Portfolio ?? new PortfolioProfile());
        var incomingPortfolio = incoming.HumanoidProfile?.Portfolio;

        if (incomingPortfolio is not null)
        {
            if ((dirty & StationRecordDirty.Region) != 0)
                portfolio.Region = incomingPortfolio.Region;
            if ((dirty & StationRecordDirty.PlanetOrColony) != 0)
                portfolio.PlanetOrColony = incomingPortfolio.PlanetOrColony;
            if ((dirty & StationRecordDirty.Address) != 0)
                portfolio.Address = incomingPortfolio.Address;
            if ((dirty & StationRecordDirty.DistinguishingFeatures) != 0)
                portfolio.DistinguishingFeatures = incomingPortfolio.DistinguishingFeatures;
            if ((dirty & StationRecordDirty.Education) != 0)
                portfolio.Education = incomingPortfolio.Education;
            if ((dirty & StationRecordDirty.WorkExperience) != 0)
                portfolio.WorkExperience = incomingPortfolio.WorkExperience;
            if ((dirty & StationRecordDirty.MaritalStatus) != 0)
                portfolio.MaritalStatusValue = incomingPortfolio.MaritalStatusValue;
            if ((dirty & StationRecordDirty.CloseRelatives) != 0)
                portfolio.CloseRelatives = incomingPortfolio.CloseRelatives;
            if ((dirty & StationRecordDirty.EmergencyContact) != 0)
                portfolio.EmergencyContact = incomingPortfolio.EmergencyContact;
        }

        // Остальные поля профиля (включая мед. черты) не редактируются общей формой,
        // поэтому берутся из сохранённой записи.
        var profile = stored.HumanoidProfile ?? incoming.HumanoidProfile;
        if (profile is not null)
            profile = profile.WithPortfolio(portfolio);

        var merged = stored with
        {
            Name = Merge(incoming.Name, stored.Name, dirty, StationRecordDirty.Name),
            Age = Merge(incoming.Age, stored.Age, dirty, StationRecordDirty.Age),
            Gender = Merge(incoming.Gender, stored.Gender, dirty, StationRecordDirty.Gender),
            Species = Merge(incoming.Species, stored.Species, dirty, StationRecordDirty.Species),
            JobPrototype = Merge(incoming.JobPrototype, stored.JobPrototype, dirty, StationRecordDirty.Job),
            Fingerprint = Merge(incoming.Fingerprint, stored.Fingerprint, dirty, StationRecordDirty.Fingerprint),
            DNA = Merge(incoming.DNA, stored.DNA, dirty, StationRecordDirty.Dna),
            Personality = Merge(incoming.Personality, stored.Personality, dirty, StationRecordDirty.Personality),
            HumanoidProfile = profile,
        };

        var sanitized = GeneralStationRecord.SanitizeRecord(merged, in ProtoMan);

        return sanitized with
        {
            Fingerprint = string.IsNullOrWhiteSpace(merged.Fingerprint) ? null : sanitized.Fingerprint,
            DNA = string.IsNullOrWhiteSpace(merged.DNA) ? null : sanitized.DNA,
        };
    }

    /// <summary>
    /// Берёт присланное значение только если пользователь менял это поле,
    /// иначе оставляет сохранённое.
    /// </summary>
    private static T Merge<T>(T incoming, T stored, StationRecordDirty dirty, StationRecordDirty field)
    {
        return (dirty & field) != 0 ? incoming : stored;
    }

    /// <summary>
    /// Проверка запрещает выставлять скрытую расу, если она не совпадает с текущей расой записи.
    /// </summary>
    private bool CanSaveRecord(GeneralStationRecord incoming, GeneralStationRecord stored)
    {
        if (!ProtoMan.TryIndex<SpeciesPrototype>(incoming.Species, out var species))
            return false;

        return !species.StationRecordsHidden || species.ID == stored.Species;
    }

    private string PrintableField(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? Loc.GetString("printed-station-records-unrecognized")
            : FormattedMessage.EscapeText(value);
    }

    private string PrintableMaritalStatus(MaritalStatus? maritalStatus)
    {
        if (maritalStatus is null)
            return Loc.GetString("printed-station-records-unrecognized");

        return Loc.GetString(
            $"lust-humanoid-profile-editor-portfolio-marital-{maritalStatus.Value.ToString().ToLowerInvariant()}-text");
    }
}
