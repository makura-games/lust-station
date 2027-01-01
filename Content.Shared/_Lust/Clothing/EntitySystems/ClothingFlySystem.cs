using Content.Shared._Lust.Clothing.Components;
using Content.Shared.Inventory;
using Content.Shared.Popups;
using Content.Shared.Tag;
using Content.Shared.Verbs;

namespace Content.Shared._Lust.Clothing.EntitySystems;

/// <summary>
///     Расстёгивание ширинки на надетой одежде.
///     Сам доступ к частям тела считается по тегам в BodyAreaTagCondition,
///     поэтому система только управляет тегом из <see cref="ClothingFlyComponent.OpenTag"/>.
/// </summary>
public sealed partial class ClothingFlySystem : EntitySystem
{
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private TagSystem _tag = default!;
    [Dependency] private SharedPopupSystem _popup = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ClothingFlyComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<ClothingFlyComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<ClothingFlyComponent, GetVerbsEvent<EquipmentVerb>>(OnGetVerbs);
        SubscribeLocalEvent<ClothingFlyComponent, InventoryRelayedEvent<GetVerbsEvent<EquipmentVerb>>>(OnGetRelayedVerbs);
    }

    private void OnStartup(Entity<ClothingFlyComponent> ent, ref ComponentStartup args)
    {
        ent.Comp.HadOpenTag = _tag.HasTag(ent.Owner, ent.Comp.OpenTag);

        if (ent.Comp.HadOpenTag || !ent.Comp.Open)
            return;

        _tag.AddTag(ent.Owner, ent.Comp.OpenTag);
    }

    private void OnShutdown(Entity<ClothingFlyComponent> ent, ref ComponentShutdown args)
    {
        if (ent.Comp.HadOpenTag || !ent.Comp.Open)
            return;

        // Сущность удаляется — тег уйдёт вместе с ней, трогать его не нужно.
        if (TerminatingOrDeleted(ent.Owner))
            return;

        _tag.RemoveTag(ent.Owner, ent.Comp.OpenTag);
    }

    private void OnGetRelayedVerbs(Entity<ClothingFlyComponent> ent, InventoryRelayedEvent<GetVerbsEvent<EquipmentVerb>> args)
    {
        OnGetVerbs(ent, ref args.Args);
    }

    private void OnGetVerbs(Entity<ClothingFlyComponent> ent, ref GetVerbsEvent<EquipmentVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        // Ширинка имеет смысл только на надетой одежде: доступ к телу считается по слотам инвентаря.
        if (!_inventory.TryGetContainingSlot(ent.Owner, out _))
            return;

        // У этой одежды низ и так открыт (например, юбка) — расстёгивать нечего.
        if (ent.Comp.HadOpenTag)
            return;

        var user = args.User;
        var verb = new EquipmentVerb
        {
            Text = Loc.GetString(ent.Comp.Open ? "clothing-fly-zip" : "clothing-fly-unzip"),
            Act = () => ToggleFly(ent, user),
        };

        args.Verbs.Add(verb);
    }

    private void ToggleFly(Entity<ClothingFlyComponent> ent, EntityUid user)
    {
        if (ent.Comp.HadOpenTag || !_inventory.TryGetContainingSlot(ent.Owner, out _))
            return;

        ent.Comp.Open = !ent.Comp.Open;
        Dirty(ent);

        if (ent.Comp.Open)
            _tag.AddTag(ent.Owner, ent.Comp.OpenTag);
        else
            _tag.RemoveTag(ent.Owner, ent.Comp.OpenTag);

        var message = Loc.GetString(ent.Comp.Open ? "clothing-fly-unzipped" : "clothing-fly-zipped", ("item", ent.Owner));
        _popup.PopupEntity(message, user, user);

        var wearer = Transform(ent.Owner).ParentUid;
        if (wearer != user && wearer.IsValid())
            _popup.PopupEntity(message, wearer, wearer);
    }
}
