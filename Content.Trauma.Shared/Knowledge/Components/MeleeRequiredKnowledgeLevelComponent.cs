using Content.Trauma.Shared.Knowledge.Systems;

namespace Content.Trauma.Shared.Knowledge.Components;

/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent, Access(typeof(MeleeRequiredKnowledgeLevelSystem))]
public sealed partial class MeleeRequiredKnowledgeLevelComponent : Component
{
    [DataField]
    public EntProtoId Knowledge;

    [DataField]
    public int RequiredSkillLevel = 25;

    [DataField]
    public float DamageDecrease = 0.5f;
}
