using Content.Shared._Lust.Clothing.Components;
using Content.Shared.DoAfter;
using Content.Shared.Inventory;
using Content.Shared.Popups;
using Content.Shared.Tag;
using Content.Shared.Verbs;
using Robust.Shared.Serialization;

namespace Content.Shared._Lust.Clothing.EntitySystems;

/// <summary>
///     Расстёгивание ширинки на надетой одежде.
///     Сам доступ к частям тела считается по тегам в BodyAreaTagCondition,
///     поэтому система только управляет тегом из <see cref="ClothingFlyComponent.OpenTag"/>.
///     На себе ширинка расстёгивается мгновенно, на другом персонаже — с задержкой
///     из <see cref="ClothingFlyComponent.OthersDelay"/>.
/// </summary>
public sealed partial class ClothingFlySystem : EntitySystem
{
    [Dependency] private InventorySystem _inventory = default!;
    [Dependency] private TagSystem _tag = default!;
    [Dependency] private SharedPopupSystem _popup = default!;
    [Dependency] private SharedDoAfterSystem _doAfter = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ClothingFlyComponent, ComponentStartup>(OnStartup);
        SubscribeLocalEvent<ClothingFlyComponent, ComponentShutdown>(OnShutdown);
        SubscribeLocalEvent<ClothingFlyComponent, GetVerbsEvent<EquipmentVerb>>(OnGetVerbs);
        SubscribeLocalEvent<ClothingFlyComponent, InventoryRelayedEvent<GetVerbsEvent<EquipmentVerb>>>(OnGetRelayedVerbs);
        SubscribeLocalEvent<ClothingFlyComponent, ClothingFlyDoAfterEvent>(OnDoAfter);
    }

    private void OnStartup(Entity<ClothingFlyComponent> ent, ref ComponentStartup args)
    {
        // Тег из прототипа (юбка) отличается от нашего только тем, что ширинку никто не расстёгивал.
        // Смотреть на один TagComponent нельзя: при загрузке карты расстёгнутый нами тег уже восстановлен,
        // и открытый комбинезон иначе считался бы закрытым навсегда.
        var hasOpenTag = _tag.HasTag(ent.Owner, ent.Comp.OpenTag);
        ent.Comp.HadOpenTag = hasOpenTag && !ent.Comp.Open;

        if (ent.Comp.HadOpenTag || !ent.Comp.Open)
            return;

        if (!hasOpenTag)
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

    private void OnGetRelayedVerbs(EntityUid uid, ClothingFlyComponent component, InventoryRelayedEvent<GetVerbsEvent<EquipmentVerb>> args)
    {
        OnGetVerbs(uid, component, args.Args);
    }

    private void OnGetVerbs(EntityUid uid, ClothingFlyComponent component, GetVerbsEvent<EquipmentVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract)
            return;

        // Ширинка имеет смысл только на надетой одежде: доступ к телу считается по слотам инвентаря.
        if (!_inventory.TryGetContainingSlot(uid, out _))
            return;

        // У этой одежды низ и так открыт (например, юбка) — расстёгивать нечего.
        if (component.HadOpenTag)
            return;

        // Этот тег перекрывает OpenTag в BodyAreaTagCondition — расстёгивание ничего не изменит.
        if (IsBlocked(uid, component))
            return;

        var user = args.User;
        var verb = new EquipmentVerb
        {
            Text = Loc.GetString(component.Open ? "clothing-fly-zip" : "clothing-fly-unzip"),
            Act = () => TryToggle(uid, component, user),
        };

        args.Verbs.Add(verb);
    }

    private bool IsBlocked(EntityUid uid, ClothingFlyComponent component)
    {
        foreach (var tag in component.BlockingTags)
        {
            if (_tag.HasTag(uid, tag))
                return true;
        }

        return false;
    }

    /// <summary>
    ///     На себе ширинка расстёгивается сразу, на другом персонаже — через do-after.
    /// </summary>
    private void TryToggle(EntityUid uid, ClothingFlyComponent component, EntityUid user)
    {
        if (component.HadOpenTag || IsBlocked(uid, component) || !_inventory.TryGetContainingSlot(uid, out _))
            return;

        // Запоминаем выбранное состояние: за время do-after ширинку могли переключить.
        var open = !component.Open;

        var wearer = Transform(uid).ParentUid;
        if (!wearer.IsValid() || wearer == user)
        {
            SetFly(uid, component, open, user);
            return;
        }

        var args = new DoAfterArgs(EntityManager, user, component.OthersDelay, new ClothingFlyDoAfterEvent(open), uid, wearer, uid)
        {
            BreakOnDamage = true,
            BreakOnMove = true,
            DistanceThreshold = 2,
        };

        _doAfter.TryStartDoAfter(args);
    }

    private void OnDoAfter(EntityUid uid, ClothingFlyComponent component, ClothingFlyDoAfterEvent args)
    {
        if (args.Cancelled || args.Handled)
            return;

        if (component.HadOpenTag || IsBlocked(uid, component) || !_inventory.TryGetContainingSlot(uid, out _))
            return;

        // За время do-after одежду могли снять или надеть на другого — тогда действие недействительно.
        if (!args.Target.HasValue || Transform(uid).ParentUid != args.Target.Value)
            return;

        SetFly(uid, component, args.Open, args.User);
    }

    private void SetFly(EntityUid uid, ClothingFlyComponent component, bool open, EntityUid user)
    {
        if (component.HadOpenTag || IsBlocked(uid, component) || !_inventory.TryGetContainingSlot(uid, out _))
            return;

        // Нужное состояние уже стоит — например, носитель успел переключить ширинку сам.
        if (component.Open == open)
            return;

        component.Open = open;
        Dirty(uid, component);

        if (component.Open)
            _tag.AddTag(uid, component.OpenTag);
        else
            _tag.RemoveTag(uid, component.OpenTag);

        var message = Loc.GetString(component.Open ? "clothing-fly-unzipped" : "clothing-fly-zipped", ("item", uid));
        _popup.PopupEntity(message, user, user);

        var wearer = Transform(uid).ParentUid;
        if (wearer != user && wearer.IsValid())
            _popup.PopupEntity(message, wearer, wearer);

        // Тег поменялся — открытая панель взаимодействий должна пересчитать доступные действия.
        var ev = new ClothingFlyToggledEvent(wearer);
        RaiseLocalEvent(ev);
    }
}

/// <summary>
///     Завершение расстёгивания ширинки на другом персонаже.
/// </summary>
[Serializable, NetSerializable]
public sealed partial class ClothingFlyDoAfterEvent : SimpleDoAfterEvent
{
    /// <summary>
    ///     Состояние ширинки, которое выбрал игрок до начала действия.
    ///     За время do-after ширинку могли переключить, поэтому применяется именно это значение.
    /// </summary>
    [DataField]
    public bool Open;

    public ClothingFlyDoAfterEvent(bool open)
    {
        Open = open;
    }

    public ClothingFlyDoAfterEvent()
    {
    }

    public override DoAfterEvent Clone() => new ClothingFlyDoAfterEvent(Open);
}
