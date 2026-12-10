#nullable enable
using System.Collections.Generic;
using Content.IntegrationTests.Fixtures;
using Content.IntegrationTests.Fixtures.Attributes;
using Content.Server.Communications;
using Content.Shared.Access;
using Content.Shared.Access.Components;
using Content.Shared.Access.Systems;
using Content.Shared.AlertLevel;
using Robust.Shared.GameObjects;
using Robust.Shared.Prototypes;

namespace Content.IntegrationTests.Tests._Lust.AlertLevel;

[TestFixture]
[TestOf(typeof(AlertLevelSystem))]
public sealed class AdditionalAlertLevelTest : GameTest
{
    [TestPrototypes]
    private const string Prototypes = @"
- type: entity
  id: TestAdditionalAlertStation
  components:
  - type: AlertLevel
    availableAlertLevels: [ Green, Blue, Yellow, Violet, Red ]

- type: entity
  id: TestAdditionalAlertReader
  components:
  - type: AccessReader
    alertAccesses:
      red: RedAlertAccesses
      yellow: YellowAlertAccesses
";

    [SidedDependency(Side.Server)] private readonly AlertLevelSystem _alert = null!;
    [SidedDependency(Side.Server)] private readonly AccessReaderSystem _access = null!;
    [SidedDependency(Side.Server)] private readonly IPrototypeManager _proto = null!;

    [Test]
    [RunOnSide(Side.Server)]
    public async Task AdditionalLevelsRespectSharedCooldown()
    {
        var station = SSpawn("TestAdditionalAlertStation");
        var comp = SComp<AlertLevelComponent>(station);

        var yellowEnabled = _alert.TrySetAdditionalLevel(station, "Yellow", true, playSound: false, announce: false);
        var cooldownStarted = comp.DelayedUntil != null;
        var forcedVioletEnabled = _alert.TrySetAdditionalLevel(station, "Violet", true, playSound: false, announce: false, force: true);
        var yellowDisableBlocked = !_alert.TrySetAdditionalLevel(station, "Yellow", false, playSound: false, announce: false);
        var yellowForceDisabled = _alert.TrySetAdditionalLevel(station, "Yellow", false, playSound: false, announce: false, force: true);

        Assert.Multiple(() =>
        {
            Assert.That(yellowEnabled, Is.True);
            Assert.That(cooldownStarted, Is.True);
            Assert.That(forcedVioletEnabled, Is.True);
            Assert.That(yellowDisableBlocked, Is.True);
            Assert.That(yellowForceDisabled, Is.True);
            Assert.That(comp.CurrentAlertLevel, Is.EqualTo(new ProtoId<AlertLevelPrototype>("Green")));
            Assert.That(comp.ActiveAdditionalLevels, Is.EquivalentTo(new[] { new ProtoId<AlertLevelPrototype>("Violet") }));
        });
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task VisualPrioritySelectsHighestActiveLevel()
    {
        var station = SSpawn("TestAdditionalAlertStation");
        var visual = new List<string>();

        void Record()
        {
            visual.Add(_alert.TryGetVisualAlertLevel(station, out var level, out _) ? level.Id : string.Empty);
        }

        _alert.TrySetAdditionalLevel(station, "Yellow", true, playSound: false, announce: false, force: true);
        Record();

        _alert.TrySetAdditionalLevel(station, "Violet", true, playSound: false, announce: false, force: true);
        Record();

        _alert.SetLevel(station, "Blue", playSound: false, announce: false, force: true);
        Record();

        _alert.SetLevel(station, "Red", playSound: false, announce: false, force: true);
        Record();

        Assert.That(visual, Is.EqualTo(new[] { "Yellow", "Violet", "Violet", "Red" }));
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task AdditionalLevelKeepsPrimaryEmergencyAccesses()
    {
        var uid = SSpawn("TestAdditionalAlertReader");
        var reader = new Entity<AccessReaderComponent>(uid, SComp<AccessReaderComponent>(uid));

        _access.UpdateAccess(reader, "red", new[] { "red", "yellow" });

        Assert.Multiple(() =>
        {
            Assert.That(reader.Comp.Group, Is.EqualTo(new ProtoId<AccessGroupPrototype>("RedAlertAccesses")));
            Assert.That(reader.Comp.AdditionalGroups, Does.Contain(new ProtoId<AccessGroupPrototype>("YellowAlertAccesses")));
            Assert.That(IsAllowed(reader, "Security"), Is.True);
            Assert.That(IsAllowed(reader, "Atmospherics"), Is.True);
            Assert.That(IsAllowed(reader, "Engineering"), Is.True);
        });
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task DisablingAdditionalLevelDropsItsGroup()
    {
        var uid = SSpawn("TestAdditionalAlertReader");
        var reader = new Entity<AccessReaderComponent>(uid, SComp<AccessReaderComponent>(uid));

        _access.UpdateAccess(reader, "red", new[] { "red", "yellow" });
        _access.UpdateAccess(reader, "red", new[] { "red" });

        Assert.That(reader.Comp.AdditionalGroups, Is.Empty);
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task MissingPrimaryGroupLeavesGroupEmpty()
    {
        var uid = SSpawn("TestAdditionalAlertReader");
        var reader = new Entity<AccessReaderComponent>(uid, SComp<AccessReaderComponent>(uid));

        _access.UpdateAccess(reader, "blue", new[] { "blue" });

        Assert.That(reader.Comp.Group, Is.Null);
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task DenyTagsOverrideAlertLevelAccessGroups()
    {
        var uid = SSpawn("TestAdditionalAlertReader");
        var reader = new Entity<AccessReaderComponent>(uid, SComp<AccessReaderComponent>(uid));

        _access.UpdateAccess(reader, "red");
        _access.SetDenyTags(reader, new HashSet<ProtoId<AccessLevelPrototype>> { "Security" });

        Assert.That(IsAllowed(reader, "Security"), Is.False);
    }

    [Test]
    [RunOnSide(Side.Server)]
    public async Task ConsoleAlertLevelAllowlistIsEnforced()
    {
        var engineering = new CommunicationsConsoleComponent { AllowedAlertLevels = new() { "Yellow" } };
        var disabled = new CommunicationsConsoleComponent { AllowedAlertLevels = new() };
        var centCom = new CommunicationsConsoleComponent { AllowedAlertLevels = new() { "Green", "Blue", "Violet", "Yellow", "Red", "Gamma" } };
        var unrestricted = new CommunicationsConsoleComponent();

        bool Allowed(CommunicationsConsoleComponent console, string level)
        {
            return CommunicationsConsoleSystem.IsAlertLevelAllowed(console, level, _proto.Index<AlertLevelPrototype>(level));
        }

        Assert.Multiple(() =>
        {
            Assert.That(Allowed(engineering, "Yellow"), Is.True);
            Assert.That(Allowed(engineering, "Violet"), Is.False);
            Assert.That(Allowed(engineering, "Green"), Is.False);
            Assert.That(Allowed(disabled, "Red"), Is.False);
            Assert.That(Allowed(centCom, "Gamma"), Is.True);
            Assert.That(Allowed(centCom, "Epsilon"), Is.False);
            Assert.That(Allowed(unrestricted, "Violet"), Is.True);
            Assert.That(Allowed(unrestricted, "Gamma"), Is.False);
            Assert.That(_proto.Index<AlertLevelPrototype>("Yellow").IsAdditional, Is.True);
            Assert.That(_proto.Index<AlertLevelPrototype>("Violet").IsAdditional, Is.True);
            Assert.That(_proto.Index<AlertLevelPrototype>("Red").IsAdditional, Is.False);
            Assert.That(_proto.Index<AlertLevelPrototype>("Gamma").IsAdditional, Is.False);
        });
    }

    private bool IsAllowed(Entity<AccessReaderComponent> reader, string tag)
    {
        return _access.IsAccessAllowedByExtendedAccess(new HashSet<ProtoId<AccessLevelPrototype>> { tag }, reader.Comp);
    }
}
