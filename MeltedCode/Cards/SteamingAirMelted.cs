using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// This block is dependencies that should be added to all other card files.
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using MegaCrit.Sts2.Core.Commands;
using Melted.MeltedCode.Powers;
// --------------------------------

namespace Melted.MeltedCode.Cards
{

    public class SteamingAirMelted() : MeltedCard(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new DynamicVar("Steam", 8)];
		protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(3);
            this.DynamicVars["Steam"].UpgradeValueBy(5);
        }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            ArgumentNullException.ThrowIfNull(this.CombatState);

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).TargetingAllOpponents(this.CombatState)
            .WithHitFx("vfx/vfx_attack_blunt", null, "heavy_attack.mp3")
            .Execute(choiceContext);
            
            await PowerCmd.Apply<SteamPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Steam"].BaseValue, this.Owner.Creature, this);
        }
	}
}
