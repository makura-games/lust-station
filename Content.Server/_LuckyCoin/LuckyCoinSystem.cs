using Content.Server.Database;
using Content.Shared._LuckyCoin;
using Content.Shared.Body;
using Content.Shared.Damage.Systems;
using Content.Shared.Gibbing;
using Content.Shared.Interaction.Events;
using Content.Shared.Popups;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Random;

namespace Content.Server._LuckyCoin;
public sealed class LuckyCoinSystem : EntitySystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly DamageableSystem _damage = default!;
    [Dependency] private GibbingSystem _gibbing = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<LuckyCoinComponent, UseInHandEvent>(OnUseInHand);
    }
    private void OnUseInHand(EntityUid uid, LuckyCoinComponent comp, UseInHandEvent args)
    {
        if (args.Handled)
        {
            return;
        }
        _audio.PlayPvs(comp.CoinFlip, uid);
        if (_random.Prob(comp.WinChance))
        {
            _popup.PopupEntity("Вам повезло!", uid, PopupType.Small);
            _damage.SetAllDamage(args.User, 0);
        }
        else
        {
            _popup.PopupEntity("Неповезло...", uid, PopupType.Small);
            _gibbing.Gib(args.User, true, user:args.User);
        }
        args.Handled = true;
    }
}