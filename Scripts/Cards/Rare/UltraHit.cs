using Blaze.Scripts.Cards;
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

namespace Blaze.Scripts.Cards.Rare;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class UltraHit : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        
        HoverTipFactory.FromKeyword(BlazeKeywords.BringOutKeyword),
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => IsUpgraded ? [] : [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(12, ValueProp.Move)];
    public UltraHit() : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Target != null)
            await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target).Execute(context);

        await BlazeMechanics.BurnOutCandledStrikesAndDefends(context, Owner);
    }

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);
}
