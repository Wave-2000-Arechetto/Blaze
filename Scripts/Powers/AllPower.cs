using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class AllPower : BlazePower
{
    private HashSet<CardType> _playedTypes = [];
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        _playedTypes = new HashSet<CardType>(_playedTypes);
    }
    public override async Task AfterCardPlayedLate(PlayerChoiceContext context, CardPlay play)
    {
        if (play.Card.Owner?.Creature != Owner) return;
        _playedTypes.Add(play.Card.Type);
        if (_playedTypes.Count < 3) return;
        _playedTypes.Clear();
        await PowerCmd.Apply<BufferAttackPower>(context, Owner, Amount, Owner, play.Card);
    }
    public override Task BeforeSideTurnStart(PlayerChoiceContext context, CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side == Owner.Side) _playedTypes.Clear();
        return Task.CompletedTask;
    }
}
