using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class DaybyDayPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    private int _cardsPlayed;
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner?.Creature != Owner) return;
        if (++_cardsPlayed < 3) return;
        _cardsPlayed = 0;
        await PowerCmd.Apply<TrainPower>(context, Owner, Amount, Owner, cardPlay.Card);
    }
}
