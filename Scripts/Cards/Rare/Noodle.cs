using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Noodle : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        
        HoverTipFactory.FromKeyword(BlazeKeywords.BringKeyword),
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust, BlazeKeywords.BringKeyword];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 3)];
    public Noodle() : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<NoodlePower>(context, Owner.Creature, DynamicVars["Amount"].BaseValue, Owner.Creature, this);
        await BlazeMechanics.BringCandledCards(context, Owner, 1);
    }

    protected override void OnUpgrade() => DynamicVars["Amount"].UpgradeValueBy(2);
}
