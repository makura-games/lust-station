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
    ///     Был ли <see cref="OpenTag"/> на предмете ещё до расстёгивания.
    ///     Заполняется системой при старте компонента, в YAML не настраивается.
    ///     Если тег уже стоит (например, у юбки), расстёгивать нечего и глагол не показывается.
    /// </summary>
    public bool HadOpenTag;
}
