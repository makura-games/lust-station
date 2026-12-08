using Content.Shared._Lust.Goblin;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Content.Shared.Inventory;

public abstract partial class InventorySystem
{
    private TimeSpan GetGoblinAdjustedDelay(EntityUid actor, TimeSpan delay)
    {
        if (!TryComp<GoblinComponent>(actor, out var goblin) || goblin.ActionSpeedMultiplier <= 0f)
            return delay;

        return delay / goblin.ActionSpeedMultiplier;
    }
}
