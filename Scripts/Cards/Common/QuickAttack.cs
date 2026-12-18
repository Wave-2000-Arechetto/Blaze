using Blaze.Scripts.Cards;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class QuickAttack : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<StrikeBlaze>(IsUpgraded),    
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword)
    ];

    

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2), new DynamicVar("Strikes",3)];
    public QuickAttack() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        for (var i = 0; i < (int)DynamicVars["Strikes"].BaseValue; i++)
        {
            var strike = CombatState.CreateCard<StrikeBlaze>(Owner);
            if (IsUpgraded)
                CardCmd.Upgrade(strike);
            strike.EnergyCost.SetThisCombat(0);
            CardCmd.ApplyKeyword(strike, CardKeyword.Exhaust);
            await CardPileCmd.AddGeneratedCardToCombat(strike, PileType.Draw, Owner, CardPilePosition.Random);
        }
        await CardPileCmd.Draw(c, DynamicVars.Cards.IntValue, Owner);
    }
    protected override void OnUpgrade() { }
}
