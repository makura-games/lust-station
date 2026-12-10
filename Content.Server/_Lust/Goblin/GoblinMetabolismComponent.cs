using Content.Shared._Sunrise.Mood;
using Content.Shared.Damage;
using Robust.Shared.Prototypes;

namespace Content.Server._Lust.Goblin;

/// <summary>
/// Токсинный обмен гоблинов: яд постепенно выводится, влияет на настроение и запускает регенерацию.
/// </summary>
[RegisterComponent]
public sealed partial class GoblinMetabolismComponent : Component
{
    /// <summary>
    /// Сколько урона ядом выводится за секунду, пока метаболизм работает.
    /// </summary>
    [DataField]
    public float PoisonDecayPerSecond = 0.03f;

    /// <summary>
    /// Ниже этого значения суммарного урона ядом гоблин получает дебаф к настроению.
    /// </summary>
    [DataField]
    public float LowToxinThreshold = 10f;

    /// <summary>
    /// Выше этого значения суммарного урона ядом включается регенерация.
    /// </summary>
    [DataField]
    public float HighToxinThreshold = 40f;

    /// <summary>
    /// Сколько клеточного урона гоблин получает за секунду при нулевом запасе яда.
    /// </summary>
    [DataField]
    public float CellularDamagePerSecond = 0.1f;

    /// <summary>
    /// Освещённость, при которой метаболизм считается остановленным из-за кромешной тьмы.
    /// </summary>
    [DataField]
    public float DarknessLightLevel = 0.1f;

    /// <summary>
    /// Эффект настроения, который выдаётся при низком запасе яда.
    /// </summary>
    [DataField]
    public ProtoId<MoodEffectPrototype> LowToxinMoodEffect = "GoblinToxinsLow";

    /// <summary>
    /// Урон, который вылечивается за тик при высоком запасе яда.
    /// </summary>
    [DataField]
    public DamageSpecifier Regeneration = new()
    {
        DamageDict =
        {
            { "Blunt", -2f },
            { "Slash", -2f },
            { "Piercing", -2f },
            { "Cellular", -2f },
            { "Heat", -2f },
        },
    };
}
