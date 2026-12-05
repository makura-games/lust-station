using Robust.Shared.GameStates;

namespace Content.Shared._Lust.Paper;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
public sealed partial class PaperSignComponent : Component
{
    /// <summary>
    /// Имена персонажей, уже подписавших этот лист (чтобы скрывать кнопку и не давать спамить).
    /// </summary>
    [DataField, AutoNetworkedField]
    public HashSet<string> SignedBy = new();
}
