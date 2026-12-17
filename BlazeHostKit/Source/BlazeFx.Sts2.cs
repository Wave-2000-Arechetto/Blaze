#nullable enable
using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Helpers;

namespace BlazeOriginalVisuals.Integration;

public static partial class BlazeFx
{
    internal static Marker2D? Center(Creature? target)
    {
        var unit = target?.GetCreatureNode();
        if (unit is null || !Live(unit) || !Live(unit.Visuals)) return null;
        var marker = unit.Visuals.VfxSpawnPosition;
        return Live(marker) ? marker : null;
    }

    /// <summary>Use inside WithHitVfxNode. AttackCommand owns AddChild and resolves each actual target.</summary>
    public static Node2D? CreateHit(Creature? target, string id, float scale = 1f, bool flip = false) =>
        CreateAt(target?.GetVfxContainer(), Center(target), id, scale, flip);

    /// <summary>Standalone cue outside AttackCommand. Anchor at the current hit position once.</summary>
    public static Node2D? PlayOn(Creature? target, string id, float scale = 1f, bool flip = false)
    {
        var layer = target?.GetVfxContainer();
        if (layer is null) return null;
        var clip = CreateAt(layer, Center(target), id, scale, flip);
        if (clip is not null) layer.AddChildSafely(clip);
        return clip;
    }

    /// <summary>Follow the creature. Store and stop the returned handle for a persistent loop.</summary>
    public static Node2D? Follow(Creature? target, string id, float scale = 1f,
        bool flip = false, bool persistent = false) =>
        Attach(Center(target), id, scale, flip, persistent);
}
