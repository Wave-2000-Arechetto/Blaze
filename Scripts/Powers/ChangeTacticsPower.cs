using Blaze.Scripts.Cards.Basic;
using Blaze.Scripts.Mechanics;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Powers;

[RegisterPower]
public sealed class ChangeTacticsPower : BlazePower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (side != Owner.Side)
            return;

        var context = new ThrowingPlayerChoiceContext();
        var wasCaster = Owner.GetPower<CasterStancePower>() != null;
        await BlazeMechanics.SwitchStance(context, Owner);
        var desiredTag = wasCaster ? CardTag.Defend : CardTag.Strike;
        var candidates = PileType.Draw.GetPile(Owner.Player).Cards.Where(c => c.Tags.Contains(desiredTag)).ToList();
        if (candidates.Count == 0)
            return;

        var card = candidates[Owner.Player.RunState.Rng.CombatCardSelection.NextInt(candidates.Count)];
        await MegaCrit.Sts2.Core.Commands.CardPileCmd.Add(card, PileType.Hand, CardPilePosition.Bottom, this);
    }
}
