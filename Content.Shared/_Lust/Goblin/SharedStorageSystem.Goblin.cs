using Content.Shared._Lust.Goblin;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Content.Shared.Storage.EntitySystems;

public abstract partial class SharedStorageSystem
{
    private float GetGoblinActionSpeed(EntityUid user)
    {
        return TryComp<GoblinComponent>(user, out var goblin) && goblin.ActionSpeedMultiplier > 0f
            ? goblin.ActionSpeedMultiplier
            : 1f;
    }
}
