using Content.Shared.Hands.EntitySystems;
using Content.Shared.Paper;
using Content.Shared.Tag;
using Content.Shared.Verbs;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Utility;

namespace Content.Shared._Lust.Paper;

public sealed class SignSystem : EntitySystem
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
        SubscribeLocalEvent<PaperSignComponent, GetVerbsEvent<AlternativeVerb>>(SignVerb);
    }

    private void SignVerb(Entity<PaperSignComponent> ent, ref GetVerbsEvent<AlternativeVerb> args)
    {
        if (_timing.CurTime < ent.Comp.NextSignTime)
            return;

        if (!args.CanAccess || !args.CanInteract)
            return;
        if (!HasPenInHands(args.User))
            return;

        var user = args.User;

        AlternativeVerb verb = new()
        {
            Text = Loc.GetString("sign-text"),
            Icon = new SpriteSpecifier.Texture(new("/Textures/_Lust/Objects/Misc/Paper/pencil.png")),
            Act = () =>
            {
                SignPaper(ent, user);
            }
        };

        args.Verbs.Add(verb);
    }

    private void SignPaper(Entity<PaperSignComponent> ent, EntityUid user)
    {
        if (_timing.CurTime < ent.Comp.NextSignTime)
            return;

        if (!HasPenInHands(user))
            return;

        if (!TryComp<PaperComponent>(ent, out var paper))
            return;

        var signature = MetaData(user).EntityName;

        var stampInfo = new StampDisplayInfo
        {
            StampedName = Loc.GetString("paper-signed-by", ("user", signature)),
            StampedColor = Color.FromHex("#1A237E")
        };

        if (_paper.TryStamp((ent, paper), stampInfo, "paper_stamp-generic"))
        {
            if (ent.Comp.SignSound != null)
            {
                _audio.PlayPredicted(ent.Comp.SignSound, ent, user);
            }

            ent.Comp.NextSignTime = _timing.CurTime + ent.Comp.Cooldown;
            Dirty(ent);
        }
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
