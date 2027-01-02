using Content.Shared._Lust.Combat;
using Content.Shared.Damage;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Weapons.Melee.Components;
using Content.Shared.Weapons.Melee.Events;

// ReSharper disable once CheckNamespace
namespace Content.Shared.Weapons.Melee;

/// <summary>
/// Применяет к урону ближнего оружия множитель, заданный компонентом атакующего.
/// </summary>
public abstract partial class SharedMeleeWeaponSystem
{
    [SubscribeLocalEvent]
    private void OnGetLustMeleeDamage(Entity<MeleeWeaponComponent> ent, ref GetMeleeDamageEvent args)
    {
        if (!TryComp<LustMeleeDamageModifierComponent>(args.User, out var modifier))
            return;

        var damageModifier = new DamageModifierSet();
        foreach (var damageType in ProtoMan.EnumeratePrototypes<DamageTypePrototype>())
        {
            damageModifier.Coefficients[damageType.ID] = modifier.Multiplier;
        }

        args.Modifiers.Add(damageModifier);
    }
}
