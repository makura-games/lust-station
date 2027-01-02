using Content.Shared._Lust.Abilities;
using Content.Shared.Actions;
using Robust.Shared.Random;

namespace Content.Server._Lust.Abilities;

public sealed partial class FabricateMushroomSystem : EntitySystem
{
    [Dependency] private SharedActionsSystem _actions = default!;
    [Dependency] private IRobustRandom _random = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<FabricateMushroomComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<FabricateMushroomComponent, FabricateMushroomActionEvent>(OnUse);
    }

    private void OnInit(EntityUid uid, FabricateMushroomComponent component, ComponentInit args)
    {
        _actions.AddAction(uid, component.ActionFabricateMushroom);
    }

    private void OnUse(EntityUid uid, FabricateMushroomComponent component, FabricateMushroomActionEvent args)
    {
        if (args.Handled)
            return;

        Spawn(_random.Pick(component.MushroomList), Transform(args.Performer).Coordinates);
        args.Handled = true;
    }
}
