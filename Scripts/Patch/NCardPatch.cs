using Godot;
using HarmonyLib;

using Blaze.Scripts.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards;

[HarmonyPatch(typeof(NCard), "Reload")]
public static class NCardFramePatch
{
    private const string OriginalPositionKey =
        "blaze_original_frame_position";

    public static float BlazeScale = 440f / 320f;
    public static float BlazeOffsetY = 0f;

    [HarmonyPostfix]
    public static void Postfix(
        NCard __instance,
        TextureRect? ____frame)
    {
        if (____frame is null || !__instance.IsNodeReady())
            return;

        // 关键：其他 MOD 的卡牌直接不处理。
        if (__instance.Model is not BlazeCard)
            return;

        TextureRect frame = ____frame;

        if (!frame.HasMeta(OriginalPositionKey))
        {
            frame.SetMeta(
                OriginalPositionKey,
                frame.Position);
        }

        Vector2 originalPosition =
            frame.GetMeta(OriginalPositionKey).AsVector2();

        frame.Scale = Vector2.One * BlazeScale;
        frame.Position =
            originalPosition + new Vector2(0f, BlazeOffsetY);
    }
}