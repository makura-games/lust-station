using Content.Shared._Lust.LuckyCoin;
using Content.Shared.Damage.Systems;
using Content.Shared.Interaction.Events;
using Robust.Shared.Audio.Systems;

namespace Content.Shared._Lust._LuckyCoin;

public abstract partial class SharedLuckyCoinSystem : EntitySystem
{
    [Dependency] private readonly DamageableSystem _damage = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;

    [SubscribeLocalEvent]
    private void OnUseInHand(EntityUid uid, LuckyCoinComponent comp, UseInHandEvent args)
    {
        if (args.Handled)
            return;

        args.Handled = true;

        var chance = comp.WinChance;
        if (_damage.GetTotalDamage(args.User) > 70)
        {
            chance += 0.2f;
        }

        _audio.PlayPredicted(comp.CoinFlip, uid, args.User);

        OnCoinResult(uid, comp, args.User, chance);

        comp.thrown++;
        Dirty(uid, comp);

        if (comp.thrown >= comp.MaxThrown)
        {
            PredictedQueueDel(uid);
        }
    }

    protected virtual void OnCoinResult(EntityUid uid, LuckyCoinComponent comp, EntityUid user, float chance)
    {
    }
}
