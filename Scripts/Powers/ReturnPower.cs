using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class ReturnPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(PlayerChoiceContext context, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Side)
            return;

        var discard = PileType.Discard.GetPile(Owner.Player).Cards;
        var count = Math.Min((int)Amount, discard.Count);
        for (var i = 0; i < count; i++)
        {
            var cards = PileType.Discard.GetPile(Owner.Player).Cards;
            if (cards.Count == 0)
                break;
            var card = cards[Owner.Player.RunState.Rng.CombatCardSelection.NextInt(cards.Count)];
            await BlazeMechanics.CandleChosenCard(context, Owner.Player, card, true);
        }
    }
}
