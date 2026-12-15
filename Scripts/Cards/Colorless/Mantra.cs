using MegaCrit.Sts2.Core.Models.CardPools;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Colorless;

[RegisterCard(typeof(TokenCardPool))]
public sealed class Mantra : BlazeEliteCard
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 4), new CardsVar(1)];
    public Mantra() : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await BlazeGeneration.Scry(context, Owner, (int)DynamicVars["Amount"].BaseValue);
        await CardPileCmd.Draw(context, DynamicVars.Cards.IntValue, Owner);
    }
    protected override void OnUpgrade() { DynamicVars["Amount"].UpgradeValueBy(1); }
}


