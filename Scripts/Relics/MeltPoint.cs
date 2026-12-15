using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Combat;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using Blaze.Scripts.Cards.Basic;

namespace Blaze.Scripts.Relics;

[RegisterRelic(typeof(BlazeRelicPool))]
public sealed class MeltPoint : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;
    public override string? CustomIconPath => $"res://Blaze/images/relic/{Id.Entry.ToLowerInvariant()}.png";
    public override string? CustomBigIconPath => CustomIconPath;
    // The original mod uses the same image for MeltPoint's outline.
    public override string? CustomIconOutlinePath => CustomIconPath;

    public override async Task AfterDeath(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, Creature target, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (target.Side != Owner.Creature.Side)
            await HealOnTrigger();
    }

    public async Task HealOnTrigger()
    {
        if (!Owner.Creature.IsAlive) return;
        Flash();
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.Heal(Owner.Creature, 2);
    }

    public override async Task AfterActEntered()
    {
        
            CardModel atk = Owner.Deck.Cards.FirstOrDefault(c => c is StrikeBlaze);
            CardModel def = Owner.Deck.Cards.FirstOrDefault(c => c is DefendBlaze);
            if (atk != null)
            {
                BlazeStartCandle.MarkCandled(atk);
            }
            if (def != null)
            {
                BlazeStartCandle.MarkCandled(def);
            }
        

    }

}

