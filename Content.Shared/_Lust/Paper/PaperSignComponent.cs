using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Shared._Lust.Paper;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class PaperSignComponent : Component
{
    [DataField]
    public SoundSpecifier? SignSound = new SoundPathSpecifier("/Audio/Items/Paper/paper_scribble1.ogg");

    [DataField]
    public TimeSpan Cooldown = TimeSpan.FromSeconds(1);

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoNetworkedField]
    public TimeSpan NextSignTime = TimeSpan.Zero;
}
