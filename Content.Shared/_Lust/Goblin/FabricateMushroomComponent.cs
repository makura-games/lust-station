using Content.Shared.Actions;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Lust.Abilities;

[RegisterComponent]
public sealed partial class FabricateMushroomComponent : Component
{
    [ViewVariables(VVAccess.ReadWrite)]
    [DataField("mushroomList")]
    public List<string> MushroomList = new()
    {
        "FoodSpaceshroomPoisoned"
    };

    [ViewVariables(VVAccess.ReadWrite), DataField]
    public EntProtoId ActionFabricateMushroom = "FabricateMushroomAction";
}

// Новое событие для кнопки
public sealed partial class FabricateMushroomActionEvent : InstantActionEvent { }