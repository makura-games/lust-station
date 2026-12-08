using Content.Shared._Lust.Borgs.Components;
using Content.Shared.Mobs;
using Content.Shared.Silicons.Borgs.Components;
using Content.Shared.Toggleable;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;

// Lust edit start - визуал сидения боргов в отдельном файле
#pragma warning disable IDE0130
namespace Content.Client.Silicons.Borgs;

public sealed partial class BorgSystem
{
    partial void UpdateLustBorgStandingVisuals(
        Entity<BorgChassisComponent?, AppearanceComponent?, SpriteComponent?> ent,
        ref bool handled)
    {
        if (!TryGetLayerState(ent, BorgVisualLayers.Body, out var bodyState))
            return;

        var alive = !_appearance.TryGetData<MobState>(ent.Owner, MobStateVisuals.State, out var mobState, ent.Comp2)
                    || mobState == MobState.Alive;
        var resting = alive
                      && _appearance.TryGetData<bool>(ent.Owner, BorgRestVisuals.Resting, out var restingVisual, ent.Comp2)
                      && restingVisual;

        // Lust edit start - перед скрытием корпуса проверяем, что нужная замена существует
        var replacementLayer = resting ? LustBorgVisualLayers.Resting : LustBorgVisualLayers.Wrecked;
        var replacementSuffix = resting ? "rest" : "wreck";
        var showReplacement = !alive || resting;

        if (showReplacement && !TrySetDerivedLayerState(ent, replacementLayer, bodyState, replacementSuffix))
        {
            HideLayer(ent, LustBorgVisualLayers.Resting);
            HideLayer(ent, LustBorgVisualLayers.Wrecked);
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), BorgVisualLayers.Body, true);
            return;
        }

        if (resting)
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), LustBorgVisualLayers.Resting, true);
        else if (TrySetDerivedLayerState(ent, LustBorgVisualLayers.Resting, bodyState, "rest"))
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), LustBorgVisualLayers.Resting, false);
        else
            HideLayer(ent, LustBorgVisualLayers.Resting);

        if (!alive)
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), LustBorgVisualLayers.Wrecked, true);
        else if (TrySetDerivedLayerState(ent, LustBorgVisualLayers.Wrecked, bodyState, "wreck"))
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), LustBorgVisualLayers.Wrecked, false);
        else
            HideLayer(ent, LustBorgVisualLayers.Wrecked);

        if (showReplacement)
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), BorgVisualLayers.Body, false);

        if (_sprite.LayerExists((ent.Owner, ent.Comp3), BorgVisualLayers.LightStatus))
        {
            var lightEnabled = _appearance.TryGetData<bool>(ent.Owner, ToggleableVisuals.Enabled, out var enabled, ent.Comp2)
                               && enabled;
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), BorgVisualLayers.LightStatus, lightEnabled);
        }

        if (!showReplacement)
        {
            return;
        }

        _sprite.LayerSetVisible((ent.Owner, ent.Comp3), BorgVisualLayers.Light, false);

        handled = true;
    }

    private bool TryGetLayerState(
        Entity<BorgChassisComponent?, AppearanceComponent?, SpriteComponent?> ent,
        Enum layer,
        out string state)
    {
        state = string.Empty;

        if (!_sprite.LayerExists((ent.Owner, ent.Comp3), layer))
            return false;

        var stateId = _sprite.LayerGetRsiState((ent.Owner, ent.Comp3), layer, RSI.StateId.Invalid);
        if (!stateId.IsValid || stateId.Name == null)
            return false;

        state = stateId.Name;
        return true;
    }

    private void HideLayer(
        Entity<BorgChassisComponent?, AppearanceComponent?, SpriteComponent?> ent,
        Enum layer)
    {
        if (_sprite.LayerExists((ent.Owner, ent.Comp3), layer))
            _sprite.LayerSetVisible((ent.Owner, ent.Comp3), layer, false);
    }

    private bool TrySetDerivedLayerState(
        Entity<BorgChassisComponent?, AppearanceComponent?, SpriteComponent?> ent,
        Enum layer,
        string bodyState,
        string suffix)
    {
        if (!_sprite.LayerExists((ent.Owner, ent.Comp3), layer))
            return false;

        var state = $"{bodyState}_{suffix}";
        var rsi = _sprite.LayerGetEffectiveRsi((ent.Owner, ent.Comp3), layer, RSI.StateId.Invalid);
        if (rsi == null || !rsi.TryGetState(state, out _))
            return false;

        _sprite.LayerSetRsiState((ent.Owner, ent.Comp3), layer, state);
        return true;
    }
}
#pragma warning restore IDE0130
// Lust edit end
