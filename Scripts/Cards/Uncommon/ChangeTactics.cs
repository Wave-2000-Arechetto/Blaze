using Blaze.Scripts.Cards;
using Blaze.Scripts.Enums;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class ChangeTactics : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromKeyword(BlazeKeywords.ChangeStanceKeyword),
        HoverTipFactory.FromPower<GuardStancePower>(),
        HoverTipFactory.FromPower<CasterStancePower>(),
    ];
    public ChangeTactics() : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self) { }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => PowerCmd.Apply<ChangeTacticsPower>(context, Owner.Creature, 1, Owner.Creature, this);
    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}
