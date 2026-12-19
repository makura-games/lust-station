using Content.Shared._Lust.Goblin;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Content.Server.Construction;

public sealed partial class ConstructionSystem
{
    private float GetGoblinActionSpeed(EntityUid user)
    {
        return TryComp<GoblinComponent>(user, out var goblin) && goblin.ActionSpeedMultiplier > 0f
            ? goblin.ActionSpeedMultiplier
            : 1f;
    }
}
