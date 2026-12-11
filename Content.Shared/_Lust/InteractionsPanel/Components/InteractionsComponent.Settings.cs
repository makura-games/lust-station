using Content.Shared.Humanoid;
using Robust.Shared.GameStates;

// Lust edit - настройки Sunrise-панели хранятся в папке форка.
#pragma warning disable IDE0130
namespace Content.Shared._Sunrise.InteractionsPanel.Data.Components;

public sealed partial class InteractionsComponent
{
    /// <summary>
    /// Whether this character allows interaction progress to decay over time.
    /// </summary>
    [ViewVariables, AutoNetworkedField]
    public bool LoveDecayEnabled = true;

    /// <summary>
    /// ERP status to restore when the interaction panel is enabled again.
    /// </summary>
    public Erp? ErpBeforePanelDisable;

    /// <summary>Персонаж, с которым недавно было взаимодействие.</summary>
    public EntityUid? LoveDecayPartner;

    /// <summary>Время последнего взаимодействия с текущим партнёром по снижению прогресса.</summary>
    public TimeSpan? LoveDecayPartnerLastInteraction;
}
