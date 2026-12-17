using Godot;
using HarmonyLib;

using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Nodes.Cards;

[HarmonyPatch(typeof(NCard), "Reload")]
public static class NCardFramePatch
{
    private const string OriginalScaleKey = "blaze_original_frame_scale";
    private const string AppliedScaleKey = "blaze_applied_frame_scale";
    private const string AppliedPositionKey = "blaze_applied_frame_position";
    private const string AppliedOffsetKey = "blaze_applied_frame_offset";
    private const string OriginalMaterialKey = "blaze_original_frame_material";
    private const string MaterialClearedKey = "blaze_frame_material_cleared";

    public static float BlazeScale = 440f / 320f;
    public static float BlazeOffsetY = 0f;

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    public static void Postfix(NCard __instance, TextureRect? ____frame)
    {
        if (____frame is null ||
            __instance.Model is null ||
            !__instance.IsNodeReady())
        {
            return;
        }

        TextureRect frame = ____frame;

        bool shouldModify =
            __instance.Model is BlazeCard ||
            __instance.Model.Pool is BlazeCardPool;

        if (shouldModify)
        {
            ApplyFrame(frame, BlazeScale, BlazeOffsetY, false);
            return;
        }

        RestoreIfModified(frame);
    }

    private static void ApplyFrame(
        TextureRect frame,
        float scale,
        float offsetY,
        bool clearMaterial)
    {
        if (!frame.HasMeta(OriginalScaleKey))
            frame.SetMeta(OriginalScaleKey, frame.Scale);

        Vector2 appliedScale = Vector2.One * scale;
        frame.Scale = appliedScale;
        frame.SetMeta(AppliedScaleKey, appliedScale);

        ApplyOffset(frame, offsetY);

        if (clearMaterial)
            ClearMaterial(frame);
    }

    private static void ApplyOffset(TextureRect frame, float offsetY)
    {
        Vector2 currentPosition = frame.Position;
        Vector2 basePosition = currentPosition;
        Vector2 newOffset = new Vector2(0f, offsetY);

        if (frame.HasMeta(AppliedPositionKey) &&
            frame.HasMeta(AppliedOffsetKey))
        {
            Vector2 lastPosition =
                frame.GetMeta(AppliedPositionKey).AsVector2();

            if (NearlyEqual(currentPosition, lastPosition))
            {
                Vector2 lastOffset =
                    frame.GetMeta(AppliedOffsetKey).AsVector2();

                basePosition = currentPosition - lastOffset;
            }
        }

        Vector2 newPosition = basePosition + newOffset;
        frame.Position = newPosition;
        frame.SetMeta(AppliedPositionKey, newPosition);
        frame.SetMeta(AppliedOffsetKey, newOffset);
    }

    private static void ClearMaterial(TextureRect frame)
    {
        if (!frame.HasMeta(MaterialClearedKey))
        {
            if (frame.Material is not null)
                frame.SetMeta(OriginalMaterialKey, frame.Material);

            frame.SetMeta(MaterialClearedKey, true);
        }

        frame.Material = null;
    }

    private static void RestoreIfModified(TextureRect frame)
    {
        RestoreScale(frame);
        RestorePosition(frame);
        RestoreMaterial(frame);
    }

    private static void RestoreScale(TextureRect frame)
    {
        if (frame.HasMeta(OriginalScaleKey))
        {
            bool scaleIsStillOurs =
                !frame.HasMeta(AppliedScaleKey) ||
                NearlyEqual(
                    frame.Scale,
                    frame.GetMeta(AppliedScaleKey).AsVector2());

            if (scaleIsStillOurs)
            {
                frame.Scale =
                    frame.GetMeta(OriginalScaleKey).AsVector2();
            }

            frame.RemoveMeta(OriginalScaleKey);
        }

        if (frame.HasMeta(AppliedScaleKey))
            frame.RemoveMeta(AppliedScaleKey);
    }

    private static void RestorePosition(TextureRect frame)
    {
        if (frame.HasMeta(AppliedPositionKey) &&
            frame.HasMeta(AppliedOffsetKey))
        {
            Vector2 lastPosition =
                frame.GetMeta(AppliedPositionKey).AsVector2();

            if (NearlyEqual(frame.Position, lastPosition))
            {
                Vector2 lastOffset =
                    frame.GetMeta(AppliedOffsetKey).AsVector2();

                frame.Position -= lastOffset;
            }
        }

        if (frame.HasMeta(AppliedPositionKey))
            frame.RemoveMeta(AppliedPositionKey);

        if (frame.HasMeta(AppliedOffsetKey))
            frame.RemoveMeta(AppliedOffsetKey);
    }

    private static void RestoreMaterial(TextureRect frame)
    {
        if (!frame.HasMeta(MaterialClearedKey))
            return;

        if (frame.Material is null && frame.HasMeta(OriginalMaterialKey))
        {
            frame.Material = frame.GetMeta(OriginalMaterialKey)
                .AsGodotObject() as Material;
        }

        if (frame.HasMeta(OriginalMaterialKey))
            frame.RemoveMeta(OriginalMaterialKey);

        frame.RemoveMeta(MaterialClearedKey);
    }

    private static bool NearlyEqual(Vector2 a, Vector2 b)
    {
        return (a - b).LengthSquared() <= 0.01f;
    }
}