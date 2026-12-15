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
public sealed class Raidian : BlazeEliteCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 2)];
    public Raidian() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await PowerCmd.Apply<StrengthPower>(context, play.Target!, -DynamicVars["Amount"].BaseValue, Owner.Creature, this);
    }
    protected override void OnUpgrade() { DynamicVars["Amount"].UpgradeValueBy(1); }
}


