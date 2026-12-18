using Blaze.Scripts.Cards;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Keywords;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class TrainStrike : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<StrikeBlaze>(),
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword)
    ];

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(9, ValueProp.Move)];
    public TrainStrike() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);
        await BlazeMechanics.StoreCandleCard(context, Owner, CombatState.CreateCard<StrikeBlaze>(Owner));
    }
    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);
}
