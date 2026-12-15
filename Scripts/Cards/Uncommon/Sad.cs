using Blaze.Scripts.Cards;
using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Cards.Curse;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Sad : BlazeCard
{
    protected override IEnumerable<MegaCrit.Sts2.Core.HoverTips.IHoverTip> AdditionalHoverTips =>
    [
        MegaCrit.Sts2.Core.HoverTips.HoverTipFactory.FromCard<global::Blaze.Scripts.Cards.Curse.CurseRepression>(),
    ];

    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(7, ValueProp.Move)];
    public Sad() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<RetainHandPower>(context, Owner.Creature, 1, Owner.Creature, this);
        var repression = CombatState.CreateCard<CurseRepression>(Owner);
        await CardPileCmd.AddGeneratedCardToCombat(repression, PileType.Draw, Owner, CardPilePosition.Bottom);
    }
    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);
}
