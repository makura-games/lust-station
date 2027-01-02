using System.Linq;
using Content.IntegrationTests.Fixtures;
using Content.Shared._Lust.ErpStatus;
using Content.Shared._Sunrise.InteractionsPanel.Data.Components;
using Content.Shared._Sunrise.InteractionsPanel.Data.Prototypes;
using Content.Shared._Sunrise.InteractionsPanel.Data.UI;
using Content.Shared.FixedPoint;
using Content.Shared.Humanoid;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;
using System.Collections.Generic;

namespace Content.IntegrationTests.Tests._Lust;

[TestFixture]
public sealed class InteractionsPanelErpLockTest : GameTest
{
    public override PoolSettings PoolSettings => new() { Connected = true };

    [Test]
    public async Task ErpLockedTargetDoesNotGainLoveTarget()
    {
        var (user, target, ids) = await SetupPair(Erp.Ask, lockErp: true);
        Assert.That(await AnyInteractionRaisesTargetLove(user, target, ids), Is.False);
    }

    [Test]
    public async Task ErpNoTargetDoesNotGainLoveTarget()
    {
        var (user, target, ids) = await SetupPair(Erp.No, lockErp: false);
        Assert.That(await AnyInteractionRaisesTargetLove(user, target, ids), Is.False);
    }

    // Контроль: без запрета хотя бы одно действие начисляет LoveTarget.
    [Test]
    public async Task UnlockedTargetGainsLoveTarget()
    {
        var (user, target, ids) = await SetupPair(Erp.Ask, lockErp: false);
        Assert.That(await AnyInteractionRaisesTargetLove(user, target, ids), Is.True);
    }

    private async Task<(EntityUid User, EntityUid Target, List<string> Ids)> SetupPair(Erp targetErp, bool lockErp)
    {
        var map = await Pair.CreateTestMap();
        var ids = new List<string>();
        EntityUid user = default, target = default;

        await Server.WaitPost(() =>
        {
            ids = Server.ProtoMan.EnumeratePrototypes<InteractionPrototype>()
                .Where(p => p.IsErp && p.LoveTarget > 0)
                .OrderBy(p => p.AppearConditions.Count)
                .Select(p => p.ID)
                .ToList();

            user = SEntMan.SpawnEntity("MobHuman", map.GridCoords);
            target = SEntMan.SpawnEntity("MobHuman", map.GridCoords);

            SEntMan.EnsureComponent<InteractionsComponent>(user);
            var targetInteractions = SEntMan.EnsureComponent<InteractionsComponent>(target);
            SEntMan.EnsureComponent<ErpStatusComponent>(target).Erp = targetErp;
            targetInteractions.LockErpInteractions = lockErp;
            targetInteractions.LoveAmount = FixedPoint2.Zero;

            Server.PlayerMan.SetAttachedEntity(ServerSession!, user);
        });

        await Server.WaitAssertion(() => Assert.That(ids, Is.Not.Empty, "Нет ERP-действий с LoveTarget > 0"));
        return (user, target, ids);
    }

    private async Task<bool> AnyInteractionRaisesTargetLove(EntityUid user, EntityUid target, List<string> ids)
    {
        var userNet = SEntMan.GetNetEntity(user);

        await Server.WaitPost(() =>
        {
            SEntMan.GetComponent<InteractionsComponent>(user).CurrentTarget = target;
            Server.System<SharedUserInterfaceSystem>().OpenUi(user, InteractionWindowUiKey.Key, user);
        });
        await Pair.RunTicksSync(5);

        foreach (var id in ids)
        {
            await Client.WaitPost(() =>
            {
                var clientUser = CEntMan.GetEntity(userNet);
                Client.System<SharedUserInterfaceSystem>()
                    .ClientSendUiMessage(clientUser, InteractionWindowUiKey.Key, new InteractionMessage(id));
            });
            await Pair.RunTicksSync(2);

            var raised = false;
            await Server.WaitPost(() =>
                raised = SEntMan.GetComponent<InteractionsComponent>(target).LoveAmount > FixedPoint2.Zero);
            if (raised)
                return true;
        }

        return false;
    }
}
