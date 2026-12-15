using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class TrainPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override bool AllowNegative => false;

    // Use the game's Strike/Defend tags, just as the original does, so the
    // effect works independently of localization and includes generated copies.
    private bool AppliesTo(CardModel? card) => card?.Owner?.Creature == Owner &&
        (card.Tags.Contains(CardTag.Strike) || card.Tags.Contains(CardTag.Defend));

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        return dealer == Owner && props.IsPoweredAttack() && AppliesTo(cardSource) ? Amount : 0m;
    }

    public override decimal ModifyBlockAdditive(Creature target, decimal block,
        ValueProp props, CardModel? cardSource, CardPlay? cardPlay)
    {
        return target == Owner && props.IsPoweredCardOrMonsterMoveBlock() && AppliesTo(cardSource) ? Amount : 0m;
    }
}
