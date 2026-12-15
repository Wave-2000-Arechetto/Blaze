using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Curse;

[RegisterCard(typeof(CurseCardPool))]
public sealed class CurseOriginium : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
    public CurseOriginium() : base(-1, CardType.Curse, CardRarity.Curse, TargetType.None) { }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (!PileType.Hand.GetPile(Owner).Cards.Contains(this)) return;
        await CreatureCmd.Damage(context, Owner.Creature, 2, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unblockable | MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, Owner.Creature, this, null);
        if (IsCandled)
            await PowerCmd.Apply<TemporaryStrengthPower>(context, Owner.Creature, 1, Owner.Creature, this);
    }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => Task.CompletedTask;
    protected override void OnUpgrade() { }
}
