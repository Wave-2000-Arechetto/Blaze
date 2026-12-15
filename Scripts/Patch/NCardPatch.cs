using Godot;
using HarmonyLib;

using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Nodes.Cards;

[HarmonyPatch(typeof(NCard), "Reload")]
public static class NCardFramePatch
{
    private const string OriginalPositionKey =
        "blaze_original_frame_position";

    private const string OriginalScaleKey =
        "blaze_original_frame_scale";

    public static float BlazeScale = 440f / 320f;
    public static float BlazeOffsetY = 0f;

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    public static void Postfix(
        NCard __instance,
        TextureRect? ____frame)
    {
        if (____frame is null || !__instance.IsNodeReady())
            return;

        TextureRect frame = ____frame;

        bool shouldModify =
            __instance.Model is BlazeCard ||
            __instance.Model?.Pool is BlazeCardPool;

        if (shouldModify)
        {
            SaveOriginalState(frame);

            Vector2 originalPosition =
                frame.GetMeta(OriginalPositionKey).AsVector2();

            frame.Scale = Vector2.One * BlazeScale;
            frame.Position =
                originalPosition + new Vector2(0f, BlazeOffsetY);

            return;
        }

        // 只恢复本补丁修改过的框，绝不重置其他 MOD 的缩放。
        RestoreIfModified(frame);
    }

    private static void SaveOriginalState(TextureRect frame)
    {
        if (!frame.HasMeta(OriginalPositionKey))
        {
            frame.SetMeta(OriginalPositionKey, frame.Position);
        }

        if (!frame.HasMeta(OriginalScaleKey))
        {
            frame.SetMeta(OriginalScaleKey, frame.Scale);
        }
    }

    private static void RestoreIfModified(TextureRect frame)
    {
        if (!frame.HasMeta(OriginalScaleKey))
            return;

        frame.Scale =
            frame.GetMeta(OriginalScaleKey).AsVector2();

        frame.RemoveMeta(OriginalScaleKey);

        if (frame.HasMeta(OriginalPositionKey))
        {
            frame.Position =
                frame.GetMeta(OriginalPositionKey).AsVector2();

            frame.RemoveMeta(OriginalPositionKey);
        }
    }
}