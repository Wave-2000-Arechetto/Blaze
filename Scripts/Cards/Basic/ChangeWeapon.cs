using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Basic;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class ChangeWeapon : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.ChangeStanceKeyword),
        HoverTipFactory.FromPower<GuardStancePower>(),
        HoverTipFactory.FromPower<CasterStancePower>(),
    ];
    public ChangeWeapon() : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay) =>
        await BlazeMechanics.SwitchStance(choiceContext, Owner.Creature);

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);    
}
