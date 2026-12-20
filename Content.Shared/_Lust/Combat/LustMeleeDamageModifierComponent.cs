using Robust.Shared.GameStates;

namespace Content.Shared._Lust.Combat;

[RegisterComponent, NetworkedComponent]
public sealed partial class LustMeleeDamageModifierComponent : Component
{
    [DataField(required: true)]
    public float Multiplier = 1f;
}
