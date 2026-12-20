using Content.Shared.Popups;
using Content.Shared.Weapons.Ranged.Events;

namespace Content.Shared._Lust.Combat;

public sealed partial class OniCombatSystem : EntitySystem
{
    [Dependency] private SharedPopupSystem _popup = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<OniCombatComponent, ShotAttemptedEvent>(OnShotAttempted);
    }

    private void OnShotAttempted(Entity<OniCombatComponent> ent, ref ShotAttemptedEvent args)
    {
        if (args.Cancelled)
            return;

        args.Cancel();
        _popup.PopupEntity(Loc.GetString("lust-oni-cannot-shoot"), ent, ent);
    }
}
