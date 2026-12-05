namespace Content.Shared.Paper;

public sealed partial class PaperSystem
{
    public void UpdatePaperInterface(Entity<PaperComponent> ent)
    {
        UpdateUserInterface(ent);
    }
}
