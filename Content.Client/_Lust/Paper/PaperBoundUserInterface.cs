// ReSharper disable once CheckNamespace
using Content.Shared.Paper;

namespace Content.Client.Paper.UI;

public sealed partial class PaperBoundUserInterface
{
    public void RefreshSignatures()
    {
        if (State is PaperComponent.PaperBoundUserInterfaceState paperState)
            _window?.Populate(paperState);
    }
}
