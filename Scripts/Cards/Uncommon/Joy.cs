using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Uncommon;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Joy : BlazeCard
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Energy", 1)];
    public Joy() : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var selected = await CardSelectCmd.FromHand(context, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, 2), c => c != this, this);
        foreach (var card in selected)
        {
            if (card.Type is CardType.Curse or CardType.Status)
                await CardCmd.Exhaust(context, card);
            else
                await CardCmd.Discard(context, card);
        }
        await PlayerCmd.GainEnergy((int)DynamicVars["Energy"].BaseValue, Owner);
    }
    protected override void OnUpgrade() => DynamicVars["Energy"].UpgradeValueBy(1);
}
