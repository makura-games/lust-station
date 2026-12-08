using Content.Shared.Strip.Components;

namespace Content.Shared._Lust.Goblin;

/// <summary>
/// Применяет расовые модификаторы гоблинов к общим системам.
/// </summary>
public sealed partial class GoblinSystem : EntitySystem
{
    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<GoblinComponent, BeforeStripEvent>(OnBeforeStrip);
    }

    private void OnBeforeStrip(Entity<GoblinComponent> ent, ref BeforeStripEvent args)
    {
        if (ent.Comp.ActionSpeedMultiplier <= 0f)
            return;

        args.Multiplier /= ent.Comp.ActionSpeedMultiplier;
    }
}
