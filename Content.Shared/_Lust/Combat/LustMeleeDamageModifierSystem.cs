using Content.Shared.Execution;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Melee.Events;
using Content.Shared.Wieldable;

namespace Content.Shared._Lust.Combat;

public sealed partial class LustMeleeDamageModifierSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        // Учитываем прибавки оружия, в том числе за двуручный хват.
        SubscribeLocalEvent<MeleeWeaponComponent, GetMeleeDamageEvent>(OnGetMeleeDamage,
            after: [typeof(SharedMeleeWeaponSystem), typeof(SharedWieldableSystem), typeof(SharedExecutionSystem)]);
    }

    private void OnGetMeleeDamage(Entity<MeleeWeaponComponent> ent, ref GetMeleeDamageEvent args)
    {
        if (TryComp<LustMeleeDamageModifierComponent>(args.User, out var modifier))
            args.Damage *= modifier.Multiplier;
    }
}
