using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Basic;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class ToCandle : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<BringCandle>(IsUpgraded),
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword),
        HoverTipFactory.FromKeyword(BlazeKeywords.BringKeyword),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [BlazeKeywords.CandleKeyword];

    public ToCandle() : base(0, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.Damage(choiceContext, Owner.Creature, 1, ValueProp.Unblockable | ValueProp.Unpowered, Owner.Creature, this, cardPlay);
        await BlazeMechanics.CandleOneFromHand(choiceContext, Owner, this);
        var candle = CombatState.CreateCard<BringCandle>(Owner);
        if (IsUpgraded)
            CardCmd.Upgrade(candle);
        await CardPileCmd.AddGeneratedCardToCombat(candle, PileType.Hand, Owner);
    }
}
