using Blaze.Scripts.Cards;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Blaze.Scripts.Cards.Curse;

[RegisterCard(typeof(CurseCardPool))]
public sealed class CurseAway : BlazeCard
{
    public CurseAway() : base(1, CardType.Curse, CardRarity.Curse, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await CreatureCmd.Damage(context, Owner.Creature, 3, MegaCrit.Sts2.Core.ValueProps.ValueProp.Unblockable | MegaCrit.Sts2.Core.ValueProps.ValueProp.Unpowered, Owner.Creature, this, play);
        await BlazeMechanics.BringCandledCards(context, Owner, 1);
    }
    protected override void OnUpgrade() { }
}
