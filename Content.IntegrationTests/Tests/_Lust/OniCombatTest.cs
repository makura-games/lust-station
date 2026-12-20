using Content.IntegrationTests.Fixtures;
using Content.Shared.FixedPoint;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Weapons.Melee;
using Content.Shared.Weapons.Ranged.Components;
using Content.Shared.Weapons.Ranged.Events;
using Content.Shared.Wieldable;
using Robust.Shared.GameObjects;

namespace Content.IntegrationTests.Tests._Lust;

public sealed class OniCombatTest : GameTest
{
    [Test]
    public async Task FireAxeDamageWithBothGrips()
    {
        var oni = await Spawn("LustMobOni");
        var demon = await Spawn("MobDemon");
        var axe = await Spawn("FireAxe");

        var pickedUp = false;
        var oneHanded = FixedPoint2.Zero;
        await Server.WaitPost(() => pickedUp = Server.System<SharedHandsSystem>().TryPickupAnyHand(oni, axe));
        await Server.WaitAssertion(() =>
        {
            Assert.That(pickedUp, Is.True);
            var melee = Server.System<SharedMeleeWeaponSystem>();
            oneHanded = melee.GetDamage(axe, demon).GetTotal();
            Assert.That(melee.GetDamage(axe, oni).GetTotal(), Is.EqualTo(oneHanded * 1.25f));
        });

        var wielded = false;
        await Server.WaitPost(() => wielded = Server.System<SharedWieldableSystem>().TryWield(axe, oni));
        await Server.WaitAssertion(() =>
        {
            Assert.That(wielded, Is.True);
            var melee = Server.System<SharedMeleeWeaponSystem>();
            var twoHanded = melee.GetDamage(axe, demon).GetTotal();
            Assert.That(twoHanded, Is.GreaterThan(oneHanded));
            Assert.That(melee.GetDamage(axe, oni).GetTotal(), Is.EqualTo(twoHanded * 1.25f));
        });
    }

    [Test]
    public async Task AttackModifiers()
    {
        var oni = await Spawn("LustMobOni");
        var demon = await Spawn("MobDemon");
        var knife = await Spawn("KitchenKnife");
        var pistol = await Spawn("WeaponPistolMk58");
        var laser = await Spawn("WeaponLaserGun");

        await Server.WaitAssertion(() =>
        {
            var melee = Server.System<SharedMeleeWeaponSystem>();
            Assert.That(melee.GetDamage(oni, oni).GetTotal(), Is.EqualTo(melee.GetDamage(demon, demon).GetTotal() * 1.25f));
            Assert.That(melee.GetDamage(knife, oni).GetTotal(), Is.EqualTo(melee.GetDamage(knife, demon).GetTotal() * 1.25f));
        });

        foreach (var weapon in new[] { pistol, laser })
        {
            var attempt = new ShotAttemptedEvent { User = oni };
            await Server.WaitPost(() =>
            {
                attempt.Used = (weapon, SEntMan.GetComponent<GunComponent>(weapon));
                SEntMan.EventBus.RaiseLocalEvent(oni, ref attempt);
            });
            await Server.WaitAssertion(() => Assert.That(attempt.Cancelled, Is.True));
        }
    }
}
