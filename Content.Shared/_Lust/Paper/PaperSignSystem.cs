using Content.Shared.Hands.EntitySystems;
using Content.Shared.Paper;
using Content.Shared.Tag;
using Content.Shared.Verbs;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Shared._Lust.Paper;

public sealed class PaperSignSystem : EntitySystem
{
    [Dependency] private readonly PaperSystem _paper = default!;
    [Dependency] private readonly IGameTiming _timing = default!;
    [Dependency] private readonly SharedAudioSystem _audio = default!;
    [Dependency] private readonly TagSystem _tag = default!;
    [Dependency] private readonly SharedHandsSystem _hands = default!;

    private static readonly ProtoId<TagPrototype> WriteTag = "Write";

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<PaperSignComponent, GetVerbsEvent<AlternativeVerb>>(OnGetVerbs);
    }

    private void OnGetVerbs(Entity<PaperSignComponent> ent, ref GetVerbsEvent<AlternativeVerb> args)
    {
        if (!CanSign(ent, args.User, args.CanAccess, args.CanInteract))
            return;

        var user = args.User;

        AlternativeVerb verb = new()
        {
            Text = Loc.GetString("sign-text"),
            Icon = new SpriteSpecifier.Texture(new("/Textures/_Lust/Objects/Misc/Paper/pencil.png")),
            Act = () => TrySign(ent, user)
        };

        args.Verbs.Add(verb);
    }

    public bool TrySign(Entity<PaperSignComponent> ent, EntityUid user)
    {
        if (_timing.CurTime < ent.Comp.NextSignTime)
            return false;

        if (!HasPenInHands(user))
            return false;

        if (!TryComp<PaperComponent>(ent, out var paper))
            return false;

        var signature = MetaData(user).EntityName;

        var stampInfo = new StampDisplayInfo
        {
            StampedName = Loc.GetString("paper-signed-by", ("user", signature)),
            StampedColor = Color.FromHex("#1A237E")
        };

        if (!_paper.TryStamp((ent, paper), stampInfo, "paper_stamp-generic"))
            return false;

        if (ent.Comp.SignSound != null)
        {
            _audio.PlayPredicted(ent.Comp.SignSound, ent, user);
        }

        ent.Comp.NextSignTime = _timing.CurTime + ent.Comp.Cooldown;
        Dirty(ent);
        return true;
    }

    private bool CanSign(Entity<PaperSignComponent> ent, EntityUid user, bool canAccess, bool canInteract)
    {
        if (!canAccess || !canInteract)
            return false;

        if (_timing.CurTime < ent.Comp.NextSignTime)
            return false;

        return HasPenInHands(user);
    }

    private bool HasPenInHands(EntityUid user)
    {
        foreach (var item in _hands.EnumerateHeld(user))
        {
            if (_tag.HasTag(item, WriteTag))
                return true;
        }

        return false;
    }
}
