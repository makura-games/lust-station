using Robust.Shared.Maths;

// ReSharper disable once CheckNamespace
namespace Content.Client.Paper.UI;

public sealed partial class StampWidget
{
    public void SetSignatureInfo(string text, Color color)
    {
        StampedByLabel.Text = text;
        StampedByLabel.FontColorOverride = color;
        ModulateSelfOverride = color;
    }
}
