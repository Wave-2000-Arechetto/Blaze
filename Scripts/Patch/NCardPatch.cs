using Godot;
using HarmonyLib;

using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Cards;

[HarmonyPatch(typeof(NCard), "Reload")]
public static class NCardFramePatch
{
    private const string OriginalPositionKey = "blaze_original_frame_position";

    public static float BlazeScale = 440f / 320f;
    
    public static float BlazeOffsetY = 0f;
    

    [HarmonyPostfix]
    public static void Postfix(NCard __instance, TextureRect? ____frame)
    {
        if (____frame is null || !__instance.IsNodeReady())
            return;

        TextureRect frame = ____frame;

        if (__instance.Model is BlazeCard card)
        {
            if (!frame.HasMeta(OriginalPositionKey))
                frame.SetMeta(OriginalPositionKey, frame.Position);

            Vector2 originalPosition = frame.GetMeta(OriginalPositionKey).AsVector2();
            float scale = BlazeScale;

            frame.Scale = Vector2.One * BlazeScale;
            frame.Position = originalPosition + new Vector2(0f, BlazeOffsetY);
            return;
        }

        frame.Scale = Vector2.One;

        if (frame.HasMeta(OriginalPositionKey))
        {
            frame.Position = frame.GetMeta(OriginalPositionKey).AsVector2();
            frame.RemoveMeta(OriginalPositionKey);
        }
    }
}