using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Commands;
using Blaze.Scripts.Enums;
using STS2RitsuLib.Keywords;
using STS2RitsuLib.Scaffolding.Content;

namespace Blaze.Scripts.Cards;

public abstract class BlazeCard : ModCardTemplate
{
    public virtual bool DealsBurnDamage => false;
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card == this && IsCandled)
            await CardCmd.Exhaust(context, this);
    }

    public bool IsCandled => this.HasModKeyword(BlazeKeywords.CandledKeyword);

    public string replaceID(string path)
    {
        return path.Replace("blaze_card_","");
    }
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: 
        $"res://Blaze/images/cards/{replaceID(Id.Entry.ToLowerInvariant())}.png",
        // 根据不同类型设置不同卡框
        FramePath: (IsCandled) switch
        {
            true => "res://Blaze/images/bg_blaze_candled.png",
            false => "res://Blaze/images/bg_blaze.png",
            
        },
        PortraitBorderPath: "res://Blaze/images/bg_border.png",
        BannerTexturePath: "res://Blaze/images/bg_banner.png"
    );

    protected BlazeCard(int energyCost, CardType type, CardRarity rarity, TargetType targetType)
        : base(energyCost, type, rarity, targetType, true)
    {
    }
}
