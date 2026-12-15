using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
namespace Blaze.Scripts.Cards.Common;
[RegisterCard(typeof(BlazeCardPool))]
public sealed class Blast : BlazeCard
{
    public override bool GainsBlock => true;
    protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(6, ValueProp.Move), new DynamicVar("Reduction", 1)];
    public Blast() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext c, CardPlay p)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, p);
        await PowerCmd.Apply<BlastPower>(c, Owner.Creature, (int)DynamicVars["Reduction"].BaseValue, Owner.Creature, this);
        if (IsCandled)
            await PowerCmd.Apply<FlameBarrierPower>(c, Owner.Creature, DynamicVars["Reduction"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars.Block.UpgradeValueBy(2); DynamicVars["Reduction"].UpgradeValueBy(1); }
}
