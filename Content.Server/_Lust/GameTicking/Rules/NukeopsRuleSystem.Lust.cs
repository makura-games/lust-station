using Content.Server.Antag;
using Content.Server.GameTicking.Rules.Components;
using Content.Shared._Lust.NukeOps;
using Robust.Server.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

// ReSharper disable once CheckNamespace
namespace Content.Server.GameTicking.Rules;

public sealed partial class NukeopsRuleSystem
{
    [Dependency] private PvsOverrideSystem _pvsOverride = default!;

    private static readonly EntProtoId LoneOpsGameRule = "LoneOpsSpawn";

    private void OnAfterAntagEntSelectedLust(Entity<NukeopsRuleComponent> ent, ref AfterAntagEntitySelectedEvent args)
    {
        if (!GameTicker.IsGameRuleActive(NukeopsGameRule)
            && !GameTicker.IsGameRuleActive(LoneOpsGameRule))
            return;

        if (args.Session is not { } session)
            return;

        var target = ent.Comp.TargetStation is not null
            ? Name(ent.Comp.TargetStation.Value)
            : "the target";

        var entityUid = args.EntityUid;
        _pvsOverride.AddSessionOverride(entityUid, session);
        var roleName = GetNukeopsRoleName(args);
        RaiseNetworkEvent(
            new NukeopsSpawnCutsceneEvent(
                GetNetEntity(args.EntityUid),
                Loc.GetString("nukeops-cutscene-role-label"),
                roleName,
                Name(ent),
                Loc.GetString("nukeops-title"),
                Loc.GetString("nukeops-welcome", ("station", target), ("name", Name(ent)))),
            session.Channel);

        Timer.Spawn(TimeSpan.FromSeconds(12.618), () =>
            _pvsOverride.RemoveSessionOverride(entityUid, session));
    }

    private string GetNukeopsRoleName(AfterAntagEntitySelectedEvent args)
    {
        var role = args.Def.PrefRoles.Count > 0
            ? args.Def.PrefRoles[0].ToString()
            : args.Def.ID;

        return role switch
        {
            "NukeopsCommander" => Loc.GetString("nukeops-role-commander"),
            "NukeopsMedic" => Loc.GetString("nukeops-role-medic"),
            _ => Loc.GetString("nukeops-role-operator"),
        };
    }
}
