using Content.Server._Sunrise.Mood;
using Content.Shared._Sunrise.Mood;
using Content.Shared.Bed.Sleep;
using Content.Shared.Damage;
using Content.Shared.Damage.Components;
using Content.Shared.Damage.Prototypes;
using Content.Shared.Damage.Systems;
using Content.Shared.Bed.Cryostorage;
using Content.Shared.Mobs.Systems;
using Robust.Shared.Light;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Server._Lust.Goblin;

/// <summary>
/// Обслуживает токсинный обмен гоблинов и связанные с ним эффекты настроения.
/// </summary>
public sealed partial class GoblinMetabolismSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private DamageableSystem _damageable = default!;
    [Dependency] private MobStateSystem _mobState = default!;
    [Dependency] private LightLevelSystem _lightLevel = default!;

    private static readonly ProtoId<DamageTypePrototype> PoisonDamage = "Poison";
    private static readonly ProtoId<DamageTypePrototype> CellularDamage = "Cellular";

    private TimeSpan _nextUpdate;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        if (_timing.CurTime < _nextUpdate)
            return;

        _nextUpdate = _timing.CurTime + TimeSpan.FromSeconds(1);

        var query = EntityQueryEnumerator<GoblinMetabolismComponent, DamageableComponent, MoodComponent>();
        while (query.MoveNext(out var uid, out var metabolism, out var damageable, out var mood))
        {
            if (!CanMetabolize(uid, metabolism))
            {
                // Снимаем дебаф, пока обмен остановлен (сон, крит, тьма, крио).
                var effectId = metabolism.LowToxinMoodEffect.Id;
                var hasLowToxinEffect = mood.CategorisedEffects.ContainsValue(effectId)
                    || mood.UncategorisedEffects.ContainsKey(effectId);
                if (hasLowToxinEffect)
                    RaiseLocalEvent(uid, new MoodRemoveEffectEvent(effectId));
        
                continue;
            }
        
            UpdateMetabolism(uid, metabolism, damageable, mood);
        }
    }

    private bool CanMetabolize(EntityUid uid, GoblinMetabolismComponent metabolism)
    {
        if (_mobState.IsDead(uid) || _mobState.IsCritical(uid) || HasComp<SleepingComponent>(uid) || HasComp<CryostorageContainedComponent>(uid))
            return false;
    
        if (_lightLevel.TryCalculateLightLevel(uid, out var lightLevel) && lightLevel <= metabolism.DarknessLightLevel)
            return false;
    
        return true;
    }

    private void UpdateMetabolism(EntityUid uid,
        GoblinMetabolismComponent metabolism,
        DamageableComponent damageable,
        MoodComponent mood)
    {
#pragma warning disable CS0618 // Нам нужен точный остаток яда для расчёта порогов
        var poison = _damageable.GetAllDamage((uid, damageable)).DamageDict.GetValueOrDefault(PoisonDamage);
#pragma warning restore CS0618
        var effectId = metabolism.LowToxinMoodEffect.Id;
        var hasLowToxinEffect = mood.CategorisedEffects.ContainsValue(effectId)
            || mood.UncategorisedEffects.ContainsKey(effectId);

        if (poison < metabolism.LowToxinThreshold)
        {
            if (!hasLowToxinEffect)
                RaiseLocalEvent(uid, new MoodEffectEvent(effectId));
        }
        else if (hasLowToxinEffect)
        {
            RaiseLocalEvent(uid, new MoodRemoveEffectEvent(effectId));
        }

        if (poison > metabolism.HighToxinThreshold)
        {
            _damageable.TryChangeDamage(uid, metabolism.Regeneration, ignoreResistances: true, origin: uid);
            var cellularHeal = new DamageSpecifier
            {
                DamageDict =
                {
                    { CellularDamage, -0.5f }, // Отрицательное значение = лечение
                },
            };
            _damageable.TryChangeDamage(uid, cellularHeal, ignoreResistances: true, origin: uid);
        }
        else if (poison <= 0f)
        {
            var cellularDamage = new DamageSpecifier
            {
                DamageDict =
                {
                    { CellularDamage, metabolism.CellularDamagePerSecond },
                },
            };
            _damageable.TryChangeDamage(uid, cellularDamage, ignoreResistances: true, origin: uid);
        }

        if (poison <= 0f)
            return;

        var poisonDecay = new DamageSpecifier
        {
            DamageDict =
            {
                { PoisonDamage, -metabolism.PoisonDecayPerSecond },
            },
        };
        _damageable.TryChangeDamage(uid, poisonDecay, ignoreResistances: true, origin: uid);
    }
}
