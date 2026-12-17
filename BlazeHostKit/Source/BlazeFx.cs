#nullable enable
using Godot;

namespace BlazeOriginalVisuals.Integration;

/// <summary>Godot main thread only. The game mounts the pack before any calls here.</summary>
public static partial class BlazeFx
{
    private const string Root = "res://BlazeOriginalVisuals/";

    internal static bool Live(Node? node) => node is not null && GodotObject.IsInstanceValid(node)
        && !node.IsQueuedForDeletion() && node.IsInsideTree();

    private static PackedScene? Scene(string path) =>
        ResourceLoader.Exists(path, "PackedScene") ? ResourceLoader.Load<PackedScene>(path) : null;

    public static PackedScene? LoadActorScene(bool alternate = false, bool back = false)
    {
        string id = alternate ? "char_1040_blaze2" : "char_017_huang";
        return Scene($"{Root}scenes/{id}_{(back ? "back" : "front")}.tscn");
    }

    // The official ID "common_ resistance_01" really contains an embedded space.
    public static PackedScene? LoadEffect(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return null;
        foreach (char c in id)
            if (!char.IsAsciiLetterOrDigit(c) && c != '_' && c != ' ') return null;
        return Scene($"{Root}vfx/clips/{id}.tscn");
    }

    private static Node2D? NewClip(string id, float scale, bool flip, bool persistent)
    {
        if (!float.IsFinite(scale) || scale <= 0) return null;
        var node = LoadEffect(id)?.Instantiate<Node2D>();
        if (node is null) return null;
        node.Scale = Vector2.One * scale;
        node.Set("visual_flip_h", flip);
        // The scene reads persistent in _ready, before the first process tick.
        node.Set("persistent", persistent);
        return node;
    }

    /// <summary>Return a detached hit node. The caller adds it to the indicated VFX layer once.</summary>
    public static Node2D? CreateAt(CanvasItem? layer, CanvasItem? anchor, string id,
        float scale = 1f, bool flip = false)
    {
        if (layer is null || anchor is null || !Live(layer) || !Live(anchor)
            || layer.GetViewport() != anchor.GetViewport()) return null;
        var t = layer.GetGlobalTransformWithCanvas();
        if (Mathf.IsZeroApprox(t.Determinant())) return null;
        Vector2 position = t.AffineInverse() * anchor.GetGlobalTransformWithCanvas().Origin;
        if (!position.IsFinite()) return null;
        var clip = NewClip(id, scale, flip, false);
        if (clip is not null) clip.Position = position;
        return clip;
    }

    /// <summary>Parent to an existing anchor. The effect inherits its transform and lifetime.</summary>
    public static Node2D? Attach(Node2D? anchor, string id, float scale = 1f,
        bool flip = false, bool persistent = false)
    {
        if (anchor is null || !Live(anchor)) return null;
        var clip = NewClip(id, scale, flip, persistent);
        if (clip is null) return null;
        anchor.AddChild(clip);
        return clip;
    }

    /// <summary>Safe for a null or already retired handle returned by this helper.</summary>
    public static void Stop(Node2D? clip)
    {
        if (clip is not null && GodotObject.IsInstanceValid(clip) && !clip.IsQueuedForDeletion())
            clip.QueueFree();
    }
}
