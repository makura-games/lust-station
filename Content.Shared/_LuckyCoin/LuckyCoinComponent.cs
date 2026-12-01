using Robust.Shared.Audio;

namespace Content.Shared._LuckyCoin;

[RegisterComponent]
public sealed partial class LuckyCoinComponent : Component
{
    [DataField]
    public float WinChance = 0.5f;
    [DataField]
    public SoundSpecifier CoinFlip = new SoundPathSpecifier("/Audio/Items/Dice/coin1.ogg");
} 