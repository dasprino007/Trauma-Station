// SPDX-License-Identifier: AGPL-3.0-or-later

using Content.Goobstation.Common.Weapons.Ranged;
using Content.Shared.Examine;
using Content.Shared.Weapons.Melee.Events;
using Content.Trauma.Shared.Knowledge.Components;
using Content.Trauma.Shared.Knowledge.Systems;
using Content.Trauma.Shared.Weapons.Melee;

namespace Content.Trauma.Shared.Weapons.Classes;

/// <summary>
/// Handles examining weapon's classes and their effects on combat.
/// </summary>
public sealed partial class WeaponClassSystem : EntitySystem
{
    [Dependency] private SharedKnowledgeSystem _knowledge = default!;
    [Dependency] private MeleeRequiredKnowledgeLevelSystem _meleeRequiredKnowledgeLevel = default!;
    [Dependency] private EntityQuery<WeaponClassComponent> _query = default!;
    [Dependency] private EntityQuery<MeleeRequiredKnowledgeLevelComponent> _requiredMeleeQuery = default!;

    public static readonly ProtoId<WeaponClassPrototype> Unarmed = "Unarmed";

    [SubscribeLocalEvent]
    private void OnExamined(Entity<WeaponClassComponent> ent, ref ExaminedEvent args)
    {
        if (!_knowledge.SkillsEnabled || !args.IsInDetailsRange || !ent.Comp.Examinable)
            return;

        var name = ProtoMan.Index(ent.Comp.Class).Name;
        args.PushMarkup($"This weapon benefits from [color=green]{name}[/color] training");
    }

    [SubscribeLocalEvent]
    private void OnGetMeleeDamage(Entity<WeaponClassComponent> ent, ref GetMeleeDamageEvent args)
    {
        if (!_knowledge.SkillsEnabled || !HasMeeleRequiredSkillLevel(args.User, ent))
            return;

        var proto = ProtoMan.Index(ent.Comp.Class);
        var level = GetSkillLevel(proto, args.User);

        args.Damage *= proto.MeleeDamage.GetCurve(level);
    }

    // TODO: reduce aiming time instead of spread slop
    [SubscribeLocalEvent]
    private void OnGetRecoilModifiers(Entity<WeaponClassComponent> ent, ref GetRecoilModifiersEvent args)
    {
        if (args.User == ent.Owner || !_knowledge.SkillsEnabled)
            return; // no actual user welp

        var proto = ProtoMan.Index(ent.Comp.Class);
        var level = GetSkillLevel(proto, args.User);
        args.Modifier /= proto.AimSpeed.GetCurve(level);
    }

    /// <summary>
    /// Whether an attack counts as unarmed, either bare handed or using an unarmed class weapon like gloves.
    /// </summary>
    public bool IsUnarmed(EntityUid user, EntityUid weapon)
        => user == weapon || _query.TryComp(weapon, out var comp) && comp.Class == Unarmed;

    public int GetSkillLevel(Entity<WeaponClassComponent> ent, EntityUid user)
        => GetSkillLevel(ProtoMan.Index(ent.Comp.Class), user);

    public int GetSkillLevel(WeaponClassPrototype proto, EntityUid user)
        => _knowledge.GetKnowledgeLevel(user, proto.Knowledge);

    public bool HasMeeleRequiredSkillLevel(EntityUid user, EntityUid weapon)
        => _requiredMeleeQuery.TryComp(weapon, out var comp)
           && _meleeRequiredKnowledgeLevel.HasRequiredKnowledgeLevel(user, comp);
}
