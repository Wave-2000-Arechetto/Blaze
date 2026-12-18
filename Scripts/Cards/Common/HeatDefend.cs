using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.HoverTips;
using Blaze.Scripts.Enums;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class HeatDefend : BlazeCard
{
    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
    [
        HoverTipFactory.FromCard<DefendBlaze>(),
        HoverTipFactory.FromKeyword(BlazeKeywords.CandleKeyword)
    ];

    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(8, ValueProp.Move)];
    public HeatDefend() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await BlazeMechanics.StoreCandleCard(context, Owner, CombatState.CreateCard<DefendBlaze>(Owner));
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
