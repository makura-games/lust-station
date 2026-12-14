using Content.Shared._Lust.NukeOps;
using Robust.Client.Graphics;
using Robust.Shared.Timing;

namespace Content.Client._Lust.NukeOps;

public sealed partial class NukeopsSpawnCutsceneSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IOverlayManager _overlayManager = default!;

    private NukeopsSpawnCutsceneOverlay? _overlay;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeNetworkEvent<NukeopsSpawnCutsceneEvent>(OnCutscene);
    }

    public override void Shutdown()
    {
        base.Shutdown();

        RemoveOverlay();
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_overlay != null && _timing.RealTime >= _overlay.EndTime)
            RemoveOverlay();
    }

    private void OnCutscene(NukeopsSpawnCutsceneEvent ev)
    {
        RemoveOverlay();
        _overlay = new NukeopsSpawnCutsceneOverlay(
            ev.Entity,
            ev.RoleLabel,
            ev.RoleName,
            ev.OperationName,
            ev.Title,
            ev.Message,
            _timing.RealTime);
        _overlayManager.AddOverlay(_overlay);
    }

    private void RemoveOverlay()
    {
        if (_overlay == null)
            return;

        _overlayManager.RemoveOverlay(_overlay);
        _overlay = null;
    }
}
