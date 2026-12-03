using Content.Server.Atmos.EntitySystems;
using Content.Shared._Lust.LuckyCoin;
using Content.Shared._Lust._LuckyCoin;
using Content.Shared.Damage.Systems;
using Content.Shared.Popups;
using Robust.Shared.Random;

namespace Content.Server._Lust._LuckyCoin;

public sealed partial class LuckyCoinSharedSystem : SharedLuckyCoinSystem
{
    [Dependency] private readonly SharedPopupSystem _popup = default!;
    [Dependency] private readonly IRobustRandom _random = default!;
    [Dependency] private readonly DamageableSystem _damage = default!;
    [Dependency] private readonly FlammableSystem _flammable = default!;

    protected override void OnCoinResult(EntityUid uid, LuckyCoinComponent comp, EntityUid user, float chance)
    {
        if (_random.Prob(chance))
        {
            _popup.PopupEntity("Вам повезло!", user, PopupType.Small);
            _damage.SetAllDamage(user, 0);
        }
        else
        {
            _popup.PopupEntity("Неповезло...", user, PopupType.Small);
            _flammable.AdjustFireStacks(user, 5f, ignite: true);
        }
    }
}
