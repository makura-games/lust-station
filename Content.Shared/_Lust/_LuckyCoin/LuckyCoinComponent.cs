using Robust.Shared.Audio;
using Robust.Shared.GameStates;

namespace Content.Shared._Lust.LuckyCoin;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class LuckyCoinComponent : Component
{
    [DataField, AutoNetworkedField]
    public int thrown = 0;

    [DataField, AutoNetworkedField]
    public int MaxThrown = 3;

    [DataField, AutoNetworkedField]
    public float WinChance = 0.5f;

    [DataField]
    public SoundSpecifier CoinFlip = new SoundPathSpecifier("/Audio/Items/Dice/coin1.ogg");
}
