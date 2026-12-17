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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.CardSelection;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
	public class DovokaInvocationMelted() : MeltedCard(-1, CardType.Skill, CardRarity.Curse, TargetType.Self), IChoosable
    {

        protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar("Downside", 1), new DynamicVar("Draw", 3)];

        public async Task OnChosen(PlayerChoiceContext choiceContext)
        {
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
            VfxCmd.PlayOnCreatureCenter(this.Owner.Creature, "vfx/vfx_flying_slash");
            
            // Copied from Void, Lose energy.
            await Cmd.Wait(0.25f); // <----- Why?
            await PlayerCmd.LoseEnergy(this.DynamicVars["Downside"].BaseValue, this.Owner);

            await CardPileCmd.Draw(choiceContext, this.DynamicVars["Draw"].BaseValue, this.Owner);
        }
    }
}
