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
public sealed class CurseFroze : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
    public CurseFroze() : base(-1, CardType.Curse, CardRarity.Curse, TargetType.None) { }
    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, MegaCrit.Sts2.Core.Combat.CombatSide side, IEnumerable<MegaCrit.Sts2.Core.Entities.Creatures.Creature> participants)
    {
        if (side == Owner.Creature.Side && PileType.Hand.GetPile(Owner).Cards.Contains(this))
        {
            await PowerCmd.Apply<DexterityPower>(context, Owner.Creature, -1, Owner.Creature, this);
            if (IsCandled)
                await PowerCmd.Apply<StrengthPower>(context, Owner.Creature, 2, Owner.Creature, this);
        }
    }
    protected override Task OnPlay(PlayerChoiceContext context, CardPlay play) => Task.CompletedTask;
    protected override void OnUpgrade() { }
}
