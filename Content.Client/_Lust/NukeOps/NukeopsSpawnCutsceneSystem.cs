using Content.Shared._Lust.NukeOps;
using Robust.Client.Graphics;
using Robust.Shared.Timing;

namespace Content.Client._Lust.NukeOps;

public sealed partial class NukeopsSpawnCutsceneSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IOverlayManager _overlay = default!;

    private NukeopsSpawnCutsceneOverlay? _cutscene;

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

    private void OnCutscene(NukeopsSpawnCutsceneEvent ev)
    {
        RemoveOverlay();
        _cutscene = new NukeopsSpawnCutsceneOverlay(
            ev.Entity,
            ev.RoleLabel,
            ev.RoleName,
            ev.OperationName,
            ev.Title,
            ev.Message,
            _timing.RealTime);
        _overlay.AddOverlay(_cutscene);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_cutscene != null && _timing.RealTime >= _cutscene.EndTime)
            RemoveOverlay();
    }

    private void RemoveOverlay()
    {
        if (_cutscene == null)
            return;

        _overlay.RemoveOverlay(_cutscene);
        _cutscene.Dispose();
        _cutscene = null;
    }
}
