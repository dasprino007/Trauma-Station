using Content.Shared.Weapons.Melee.Events;
using Content.Trauma.Shared.Knowledge.Components;

namespace Content.Trauma.Shared.Knowledge.Systems;

/// <summary>
/// This handles...
/// </summary>
public sealed partial class MeleeRequiredKnowledgeLevelSystem : EntitySystem
{
    [Dependency] private SharedKnowledgeSystem _knowledge = default!;

    [SubscribeLocalEvent]
    private void OnGetMeleeDamage(Entity<MeleeRequiredKnowledgeLevelComponent> ent, ref GetMeleeDamageEvent args)
    {
        if (!_knowledge.SkillsEnabled || HasRequiredKnowledgeLevel(args.User, ent.Comp))
            return;

        args.Damage *= ent.Comp.DamageDecrease;
    }

    public bool HasRequiredKnowledgeLevel(EntityUid user, MeleeRequiredKnowledgeLevelComponent comp)
    {
        var proto = ProtoMan.Index(comp.Knowledge);
        var level = _knowledge.GetKnowledgeLevel(user,  proto);

        return level > comp.RequiredSkillLevel;
    }
}
