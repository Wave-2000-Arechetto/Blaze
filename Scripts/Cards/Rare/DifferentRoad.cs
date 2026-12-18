using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.HoverTips;
using Blaze.Scripts.Enums;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class DifferentRoad : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        
        HoverTipFactory.FromKeyword(BlazeKeywords.BringKeyword),
    ];

    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, BlazeKeywords.BringKeyword];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 0)];
    public DifferentRoad() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var player = Owner;
        var hand = PileType.Hand.GetPile(player).Cards.ToList();
        var amount = hand.Count - (hand.Contains(this) ? 1 : 0) + (int)DynamicVars["Amount"].BaseValue;
        foreach (var card in hand)
        {
            if (card != this)
                await CardCmd.Exhaust(context, card);
        }
        await BlazeMechanics.BringCandledCards(context, player, amount);
    }

    protected override void OnUpgrade() => DynamicVars["Amount"].UpgradeValueBy(1);
}
