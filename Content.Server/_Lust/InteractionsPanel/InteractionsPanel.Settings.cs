using Content.Shared._Sunrise.InteractionsPanel.Data.Components;
using Content.Shared._Sunrise.InteractionsPanel.Data.UI;
using Content.Shared._Lust.ErpStatus;
using Content.Shared.Humanoid;

// Lust edit - расширение Sunrise-панели хранится в папке форка.
#pragma warning disable IDE0130
namespace Content.Server._Sunrise.InteractionsPanel;

public partial class InteractionsPanel
{
    private void OnSetInteractionPanelEnabled(
        Entity<InteractionsComponent> ent,
        ref SetInteractionPanelEnabledMessage args)
    {
        TrySetInteractionPanelEnabled(ent.AsNullable(), args.Enabled);
    }

    private void OnSetLoveDecayEnabled(
        Entity<InteractionsComponent> ent,
        ref SetLoveDecayEnabledMessage args)
    {
        TrySetLoveDecayEnabled(ent.AsNullable(), args.Enabled);
    }

    /// <summary>
    /// Tries to change whether the owner's interaction panel is available.
    /// </summary>
    public bool TrySetInteractionPanelEnabled(Entity<InteractionsComponent?> ent, bool enabled)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        if (!CanSetInteractionPanelEnabled(ent, enabled))
            return false;

        DoSetInteractionPanelEnabled((ent.Owner, ent.Comp), enabled);
        return true;
    }

    /// <summary>
    /// Checks whether the owner's interaction-panel availability can be changed.
    /// </summary>
    public bool CanSetInteractionPanelEnabled(
        Entity<InteractionsComponent?> ent,
        bool enabled,
        bool quiet = false)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.Erp != enabled;
    }

    private void DoSetInteractionPanelEnabled(Entity<InteractionsComponent> ent, bool enabled)
    {
        ent.Comp.Erp = enabled;

        if (TryComp<ErpStatusComponent>(ent, out var erpStatus))
        {
            var oldErp = erpStatus.Erp;
            var newErp = enabled
                ? ent.Comp.ErpBeforePanelDisable ?? oldErp
                : Erp.No;

            ent.Comp.ErpBeforePanelDisable = enabled ? null : oldErp;

            if (oldErp != newErp)
            {
                erpStatus.Erp = newErp;
                Dirty(ent, erpStatus);
                RaiseLocalEvent(ent.Owner, new ErpChangedEvent(oldErp, newErp));
            }
        }
        else if (enabled)
        {
            ent.Comp.ErpBeforePanelDisable = null;
        }

        Dirty(ent);

        if (!enabled)
        {
            ClosePanelsTargeting(ent);
            UpdateOwnerUIState(ent);
            return;
        }

        UpdateOwnerUIState(ent);
    }

    /// <summary>
    /// Tries to change the owner's automatic interaction-progress decay preference.
    /// </summary>
    public bool TrySetLoveDecayEnabled(Entity<InteractionsComponent?> ent, bool enabled)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        if (!CanSetLoveDecayEnabled(ent, enabled))
            return false;

        DoSetLoveDecayEnabled((ent.Owner, ent.Comp), enabled);
        return true;
    }

    /// <summary>
    /// Checks whether the owner's automatic interaction-progress decay preference can be changed.
    /// </summary>
    public bool CanSetLoveDecayEnabled(
        Entity<InteractionsComponent?> ent,
        bool enabled,
        bool quiet = false)
    {
        if (!Resolve(ent, ref ent.Comp))
            return false;

        return ent.Comp.LoveDecayEnabled != enabled;
    }

    private void DoSetLoveDecayEnabled(Entity<InteractionsComponent> ent, bool enabled)
    {
        SetLoveDecayEnabledValue(ent, enabled);
        UpdateOwnerUIState(ent);
    }

    private bool ShouldDecayLove(Entity<InteractionsComponent> ent)
    {
        if (ent.Comp.LoveDecayPartner is not { } partner ||
            !TryComp<InteractionsComponent>(partner, out var partnerInteractions) ||
            partnerInteractions.LoveDecayPartner != ent.Owner)
            return ent.Comp.LoveDecayEnabled;

        return ent.Comp.LoveDecayEnabled || partnerInteractions.LoveDecayEnabled;
    }

    private static readonly TimeSpan LoveDecayPartnerTimeout = TimeSpan.FromMinutes(5);

    private void TrackLoveDecayPartner(EntityUid user, EntityUid target)
    {
        if (!TryComp<InteractionsComponent>(user, out var userInteractions) ||
            !TryComp<InteractionsComponent>(target, out var targetInteractions))
            return;

        var now = _gameTiming.CurTime;
        userInteractions.LoveDecayPartner = target;
        userInteractions.LoveDecayPartnerLastInteraction = now;
        targetInteractions.LoveDecayPartner = user;
        targetInteractions.LoveDecayPartnerLastInteraction = now;
    }

    private void UpdateLoveDecayPartner(EntityUid uid, InteractionsComponent interactions)
    {
        if (interactions.LoveDecayPartner is not { } partner)
            return;

        if (interactions.LoveDecayPartnerLastInteraction is { } lastInteraction &&
            _gameTiming.CurTime - lastInteraction < LoveDecayPartnerTimeout)
            return;

        interactions.LoveDecayPartner = null;
        interactions.LoveDecayPartnerLastInteraction = null;

        if (TryComp<InteractionsComponent>(partner, out var partnerInteractions) &&
            partnerInteractions.LoveDecayPartner == uid)
        {
            partnerInteractions.LoveDecayPartner = null;
            partnerInteractions.LoveDecayPartnerLastInteraction = null;
        }
    }

    private void SetLoveDecayEnabledValue(Entity<InteractionsComponent> ent, bool enabled)
    {
        if (ent.Comp.LoveDecayEnabled == enabled)
            return;

        ent.Comp.LoveDecayEnabled = enabled;
        Dirty(ent);
    }

    private void UpdateOwnerUIState(Entity<InteractionsComponent> ent)
    {
        if (ent.Comp.CurrentTarget is not { } target)
            return;

        if (!_ui.IsUiOpen(ent.Owner, InteractionWindowUiKey.Key))
            return;

        _ui.SetUiState(ent.Owner, InteractionWindowUiKey.Key, PrepareUIState(ent, target));
    }

    private void ClosePanelsTargeting(EntityUid target)
    {
        var panelsToClose = new List<EntityUid>();
        var query = EntityQueryEnumerator<InteractionsComponent>();
        while (query.MoveNext(out var observer, out var interactions))
        {
            // Lust edit - не закрывает собственную панель владельца при отключении.
            if (observer == target || interactions.CurrentTarget != target)
                continue;

            if (!_ui.IsUiOpen(observer, InteractionWindowUiKey.Key))
                continue;

            panelsToClose.Add(observer);
        }

        foreach (var observer in panelsToClose)
        {
            _ui.CloseUi(observer, InteractionWindowUiKey.Key);
        }
    }

    private bool TryOpenUI(Entity<UserInterfaceComponent?> user, EntityUid target)
    {
        if (!CanOpenUI(user, target))
            return false;

        OpenUI(user, target);
        return true;
    }

    private bool CanOpenUI(EntityUid user, EntityUid target)
    {
        if (user == target)
            return true;

        return TryComp<InteractionsComponent>(user, out var userInteractions) && userInteractions.Erp &&
               TryComp<InteractionsComponent>(target, out var targetInteractions) && targetInteractions.Erp;
    }
}
