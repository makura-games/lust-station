using Content.Shared.Tag;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Lust.Clothing.Components;

/// <summary>
///     Позволяет расстёгивать и застёгивать ширинку у надетой одежды.
///     Пока ширинка расстёгнута, предмет получает тег из <see cref="OpenTag"/>,
///     поэтому условия панели взаимодействий (BodyAreaTagCondition) считают пах открытым.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class ClothingFlyComponent : Component
{
    /// <summary>
    ///     Тег, который добавляется предмету, пока ширинка расстёгнута.
    ///     Для комбинезонов это NudeBottom: он открывает низ тела для панели взаимодействий.
    /// </summary>
    [DataField(required: true), AutoNetworkedField]
    public ProtoId<TagPrototype> OpenTag;

    /// <summary>
    ///     Расстёгнута ли ширинка.
    /// </summary>
    [DataField, AutoNetworkedField]
    public bool Open;

    /// <summary>
    ///     Сколько времени занимает расстёгивание или застёгивание ширинки на другом персонаже.
    ///     На себе действие всегда срабатывает мгновенно. Настраивается в YAML.
    /// </summary>
    [DataField]
    public TimeSpan OthersDelay = TimeSpan.FromSeconds(5);

    /// <summary>
    ///     Теги, которые перекрывают <see cref="OpenTag"/> в BodyAreaTagCondition, например CommandSuit.
    ///     Если у одежды есть такой тег, расстёгивание ничего не откроет, поэтому глагол не показывается.
    ///     Настраивается в YAML.
    /// </summary>
    [DataField]
    public HashSet<ProtoId<TagPrototype>> BlockingTags = new();

    /// <summary>
    ///     Был ли <see cref="OpenTag"/> на предмете ещё до расстёгивания.
    ///     Заполняется системой при старте компонента, в YAML не настраивается.
    ///     Если тег уже стоит (например, у юбки), расстёгивать нечего и глагол не показывается.
    /// </summary>
    public bool HadOpenTag;
}

/// <summary>
///     Поднимается после расстёгивания или застёгивания ширинки.
///     Нужно, чтобы уже открытая панель взаимодействий пересчитала доступные действия,
///     иначе доступ к паху появляется только после повторного открытия панели.
/// </summary>
public sealed class ClothingFlyToggledEvent(EntityUid wearer) : EntityEventArgs
{
    /// <summary>
    ///     Тот, на кого надета одежда с ширинкой.
    /// </summary>
    public EntityUid Wearer { get; } = wearer;
}
