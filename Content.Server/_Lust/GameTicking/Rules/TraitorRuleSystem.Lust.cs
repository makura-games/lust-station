using Content.Server.Antag;
using Content.Server.GameTicking.Rules.Components;
using Content.Shared._Lust.NukeOps;

// ReSharper disable once CheckNamespace
namespace Content.Server.GameTicking.Rules;

public sealed partial class TraitorRuleSystem
{
    private void OnAfterEntitySelectedLust(Entity<TraitorRuleComponent> ent, ref AfterAntagEntitySelectedEvent args)
    {
        if (args.Session is not { } session)
            return;

        var isSleeper = args.Def.PrefRoles.Contains("TraitorSleeper");
        var roleName = isSleeper
            ? Loc.GetString("roles-antag-syndicate-agent-sleeper-name")
            : Loc.GetString("roles-antag-syndicate-agent-name");
        var title = isSleeper
            ? Loc.GetString("traitor-cutscene-sleeper-title")
            : Loc.GetString("traitor-cutscene-title");

        RaiseNetworkEvent(
            new NukeopsSpawnCutsceneEvent(
                GetNetEntity(args.EntityUid),
                Loc.GetString("traitor-cutscene-role-label"),
                roleName,
                Loc.GetString("traitor-title"),
                title,
                Loc.GetString("traitor-cutscene-message")),
            session.Channel);
    }
}
