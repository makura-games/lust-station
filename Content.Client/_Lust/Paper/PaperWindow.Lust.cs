using Content.Shared._Lust.Paper;
using Robust.Shared.GameObjects;
using Robust.Shared.IoC;
using Robust.Shared.Localization;
using Robust.Shared.Maths;

// ReSharper disable once CheckNamespace
namespace Content.Client.Paper.UI;

public sealed partial class PaperWindow
{
    private void PopulateSignatures(EntityUid paperUid)
    {
        var entMan = IoCManager.Resolve<IEntityManager>();
        if (!entMan.TryGetComponent<PaperSignComponent>(paperUid, out var signComp))
            return;

        var signColor = Color.FromHex("#1A237E");

        foreach (var signer in signComp.SignedBy)
        {
            var widget = new StampWidget();
            widget.SetSignatureInfo(Loc.GetString("paper-sign-ui-entry", ("user", signer)), signColor);
            StampDisplay.AddStamp(widget);
        }
    }
}
