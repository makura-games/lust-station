using Robust.Shared.GameStates;

namespace Content.Shared._Lust.Combat;

[RegisterComponent, NetworkedComponent]
public sealed partial class LustMeleeDamageModifierComponent : Component
{
    /// <summary>
    /// Множитель урона атакующего в ближнем бою после учёта прибавок оружия.
    /// </summary>
    [DataField(required: true)]
    public float Multiplier = 1f;
}
