using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Drunk : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword),
        
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    public Drunk() : base(1, CardType.Power, CardRarity.Rare, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<ConfusedPower>(context, Owner.Creature, 1, Owner.Creature, this);
        await PowerCmd.Apply<DrunkPower>(context, Owner.Creature, DynamicVars.Cards.IntValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { EnergyCost.UpgradeBy(-1); }
}

