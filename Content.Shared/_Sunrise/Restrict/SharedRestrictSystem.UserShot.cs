using Content.Shared.Weapons.Ranged.Events;
using Robust.Shared.Random;

namespace Content.Shared._Sunrise.Restrict;

/// <summary>
/// Обрабатывает запреты стрельбы, заданные компонентом непосредственно на стрелке.
/// </summary>
public abstract partial class SharedRestrictSystem
{
    [SubscribeLocalEvent]
    private void OnUserShotAttempt(Entity<RestrictByUserTagComponent> ent, ref ShotAttemptedEvent args)
    {
        if (ent.Owner != args.User || ent.Owner == args.Used.Owner || args.Cancelled)
            return;

        args.Cancel();
        if (ent.Comp.Messages.Count != 0)
            _popup.PopupEntity(Loc.GetString(_random.Pick(ent.Comp.Messages)), args.User, args.User);
    }
}
