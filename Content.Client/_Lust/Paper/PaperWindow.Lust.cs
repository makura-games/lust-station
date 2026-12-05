using Content.Shared._Lust.Paper;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Localization;

// ReSharper disable once CheckNamespace
namespace Content.Client.Paper.UI;

public sealed partial class PaperWindow
{
    private void PopulateSignatures(EntityUid paperUid)
    {
        var entMan = IoCManager.Resolve<IEntityManager>();
        if (!entMan.TryGetComponent<PaperSignComponent>(paperUid, out var signComp))
            return;

        foreach (var signer in signComp.SignedBy)
        {
            var widget = new StampWidget();
            widget.SetSignatureInfo(Loc.GetString("paper-sign-ui-entry", ("user", signer)), signComp.SignColor);
            StampDisplay.AddStamp(widget);
        }
    }
}
