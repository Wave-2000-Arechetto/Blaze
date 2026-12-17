#nullable enable
using Godot;
using MegaCrit.Sts2.Core.Animation;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using STS2RitsuLib.Scaffolding.Godot;

namespace BlazeOriginalVisuals.Integration;

/// <summary>Optional whole-actor integration with RitsuLib. No character or attack is registered here.</summary>
public static class BlazeActor
{
    public static NCreatureVisuals? Create(bool alternate = false, bool back = false)
    {
        var scene = BlazeFx.LoadActorScene(alternate, back);
        return scene is null ? null : CreatePrepared(scene);
    }

    public static NCreatureVisuals CreatePrepared(PackedScene scene) =>
        RitsuGodotNodeFactories.CreateFromScene<NCreatureVisuals>(scene);

    /// <summary>Minimal mapping for the four shipped rigs. Merge with custom host triggers as needed.</summary>
    public static CreatureAnimator CreateAnimator(MegaSprite controller)
    {
        var idle = new AnimState("Idle", isLooping: true);
        var attack = new AnimState("Attack") { NextState = idle };
        var animator = new CreatureAnimator(idle, controller);
        animator.AddAnyState("Idle", idle);
        animator.AddAnyState("Relaxed", idle);
        animator.AddAnyState("Attack", attack);
        // Only the front-facing rigs have Die. None of these rigs exports a hurt clip.
        if (controller.HasAnimation("Die")) animator.AddAnyState("Dead", new AnimState("Die"));
        return animator;
    }

    private static NCreatureVisuals? VisualsOf(Creature? actor)
    {
        var unit = actor?.GetCreatureNode();
        return unit is not null && BlazeFx.Live(unit) ? unit.Visuals : null;
    }

    private static Node? Bind(NCreatureVisuals? visuals, Node2D? marker)
    {
        if (visuals is null || marker is null || !BlazeFx.Live(visuals) || !BlazeFx.Live(marker)
            || visuals.GetViewport() != marker.GetViewport() || visuals.SpineBody?.IsAnimationStateReady() != true)
            return null;
        var p = visuals.GetNodeOrNull<Node>("Presentation");
        if (p is null || !BlazeFx.Live(p) || !p.IsNodeReady() || !p.HasMethod("skill_three_hit")
            || !p.HasMethod("play_action") || !p.HasMethod("set_target")) return null;
        p.Call("set_target", marker);
        return p;
    }

    /// <summary>Call before the native attack trigger. Does not itself start an animation.</summary>
    public static bool SetTarget(Creature? actor, Creature? target) =>
        SetTarget(VisualsOf(actor), BlazeFx.Center(target));

    public static bool SetTarget(NCreatureVisuals? visuals, Node2D? marker) => Bind(visuals, marker) is not null;

    /// <summary>For a host-driven combo. Avoid firing the native Attack trigger for the same action.</summary>
    public static bool Play(Creature? actor, Creature? target, string action) =>
        Play(VisualsOf(actor), BlazeFx.Center(target), action);

    public static bool Play(NCreatureVisuals? visuals, Node2D? marker, string action)
    {
        if (action is not ("attack" or "skill_1" or "skill_2" or "skill_3" or "revive")) return false;
        var p = Bind(visuals, marker);
        if (p is null || (action == "revive" && !IsAlternate(p))) return false;
        p.Call("play_action", action);
        return true;
    }

    /// <summary>Play only the visual burst when the host resolves a third-skill hit.</summary>
    public static bool SkillThreeHit(Creature? actor, Creature? target) =>
        SkillThreeHit(VisualsOf(actor), BlazeFx.Center(target));

    public static bool SkillThreeHit(NCreatureVisuals? visuals, Node2D? marker)
    {
        var p = Bind(visuals, marker);
        if (p is null || !IsAlternate(p)) return false;
        p.Call("skill_three_hit");
        return true;
    }

    private static bool IsAlternate(Node p) =>
        p.Get("profile_path").AsString().StartsWith("res://BlazeOriginalVisuals/profiles/char_1040_blaze2_",
            System.StringComparison.Ordinal);
}
