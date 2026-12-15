using Blaze.Scripts.Cards;
using Blaze.Scripts.Pools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Common;

[RegisterCard(typeof(BlazeCardPool))]
public sealed class Terrible : BlazeCard
{
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Amount", 2), new DynamicVar("Weak", 1)];

    public Terrible() : base(0, CardType.Skill, CardRarity.Common, TargetType.Self) { }

    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        var amount = (int)DynamicVars["Amount"].BaseValue;
        await PowerCmd.Apply<TemporaryStrengthPower>(context, Owner.Creature, amount, Owner.Creature, this);
        await PowerCmd.Apply<TemporaryDexterityPower>(context, Owner.Creature, amount, Owner.Creature, this);
        foreach (var enemy in CombatState.HittableEnemies)
            await PowerCmd.Apply<WeakPower>(context, enemy, (int)DynamicVars["Weak"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() => DynamicVars["Amount"].UpgradeValueBy(1);
}
