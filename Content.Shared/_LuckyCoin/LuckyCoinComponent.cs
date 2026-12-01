namespace Content.Shared._LuckyCoin;

[RegisterComponent]
public sealed partial class LuckyCoinComponent : Component
{
    [DataField]
    public float WinChance = 0.5f;
} 