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

    public override CardAssetProfile AssetProfile
    {
        get
        {
            var name = System.Text.RegularExpressions.Regex.Replace(GetType().Name, "([a-z0-9])([A-Z])", "$1_$2")
                .ToLowerInvariant();
            var profile = base.AssetProfile with { PortraitPath = $"res://Blaze/images/cards/{name}.png" };
            if (!IsCandled)
            {
                return profile;
            }

            var candledFramePath = Type switch
            {
                CardType.Attack => "res://Blaze/images/bg_attack_track_512.png",
                CardType.Power => "res://Blaze/images/bg_power_track_512.png",
                _ => "res://Blaze/images/bg_skill_track_512.png"
            };

            return profile with { FramePath = candledFramePath };
        }
    }

    protected BlazeCard(int energyCost, CardType type, CardRarity rarity, TargetType targetType)
        : base(energyCost, type, rarity, targetType, true)
    {
    }
}
