using MegaCrit.Sts2.Core.Models.CardPools;
using Blaze.Scripts.Pools;
using Blaze.Scripts.Mechanics;
using Blaze.Scripts.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;

namespace Blaze.Scripts.Cards.Colorless;

[RegisterCard(typeof(TokenCardPool))]
public sealed class Rosmontis : BlazeEliteCard
{
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(10, ValueProp.Move), new DamageVar("SplashDamage", 2, ValueProp.Move)];
    public Rosmontis() : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) { }
    protected override async Task OnPlay(PlayerChoiceContext context, CardPlay play)
    {
        await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this, play).Targeting(play.Target!).Execute(context);
        for (var i = 0; i < 3 && CombatState.HittableEnemies.Any(); i++)
            await DamageCmd.Attack(DynamicVars["SplashDamage"].BaseValue).FromCard(this, play).TargetingAllOpponents(CombatState).Execute(context);
    }
    protected override void OnUpgrade() { DynamicVars.Damage.UpgradeValueBy(3); DynamicVars["SplashDamage"].UpgradeValueBy(1); }
}


