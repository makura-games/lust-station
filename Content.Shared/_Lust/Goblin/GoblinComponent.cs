using Robust.Shared.GameStates;

namespace Content.Shared._Lust.Goblin;

/// <summary>
/// Расовые особенности гоблинов: ускоренные бытовые действия и обострённый слух.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class GoblinComponent : Component
{
    /// <summary>
    /// Во сколько раз гоблин различает шёпот дальше обычного.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float WhisperRangeMultiplier = 2f;

    /// <summary>
    /// Во сколько раз быстрее гоблин надевает и снимает вещи, обыскивает пешек и строит.
    /// </summary>
    [DataField, AutoNetworkedField]
    public float ActionSpeedMultiplier = 2f;
}
