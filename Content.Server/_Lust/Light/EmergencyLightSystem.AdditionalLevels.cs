using Content.Server.Light.Components;
using Content.Shared.AlertLevel;
using Content.Shared.Light;
using Content.Shared.Light.Components;
using Content.Shared.Station.Components;
using Robust.Server.GameObjects;

#pragma warning disable IDE0130
namespace Content.Server.Light.EntitySystems;

public sealed partial class EmergencyLightSystem
{
    private void OnAdditionalAlertLevelChanged(ref AdditionalAlertLevelChangedEvent ev)
    {
        UpdateStationLights(ev.Station);
    }

    private void UpdateStationLights(EntityUid station)
    {
        if (!_alert.TryGetVisualAlertLevel(station, out _, out var level))
            return;

        var query = EntityQueryEnumerator<EmergencyLightComponent, PointLightComponent, AppearanceComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var light, out var pointLight, out var appearance, out var xform))
        {
            if (CompOrNull<StationMemberComponent>(xform.GridUid)?.Station != station)
                continue;

            _pointLight.SetColor(uid, level.EmergencyLightColor, pointLight);
            _appearance.SetData(uid, EmergencyLightVisuals.Color, level.EmergencyLightColor, appearance);

            if (level.ForceEnableEmergencyLights && !light.ForciblyEnabled)
            {
                light.ForciblyEnabled = true;
                TurnOn((uid, light));
            }
            else if (!level.ForceEnableEmergencyLights && light.ForciblyEnabled)
            {
                light.ForciblyEnabled = false;
                UpdateState((uid, light));
            }
        }
    }
}
