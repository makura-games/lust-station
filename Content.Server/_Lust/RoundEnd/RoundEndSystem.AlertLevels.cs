using Content.Shared.AlertLevel;

#pragma warning disable IDE0130
namespace Content.Server.RoundEnd;

public sealed partial class RoundEndSystem
{
    private TimeSpan GetAlertLevelShuttleTime(AlertLevelComponent alert)
    {
        var duration = ProtoMan.Index(alert.CurrentAlertLevel).ShuttleTime;

        foreach (var level in alert.ActiveAdditionalLevels)
        {
            if (ProtoMan.Resolve(level, out var prototype) && prototype.ShuttleTime > duration)
                duration = prototype.ShuttleTime;
        }

        return duration;
    }
}
