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
// --------------------------------

namespace Melted.MeltedCode.Cards
{

public class AlturumInvocationMelted() : MeltedCard(-1, CardType.Skill, CardRarity.Curse, TargetType.Self), IChoosable
    {

        protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Downside", 1), new DynamicVar("Power", 1)];

        public async Task OnChosen(PlayerChoiceContext choiceContext)
        {
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
            foreach (Creature enemy in this.Owner.Creature.CombatState.HittableEnemies)
            {
                await PowerCmd.Apply<VulnerablePower>(choiceContext, enemy, this.DynamicVars["Power"].BaseValue, this.Owner.Creature, this);
            }
            await PowerCmd.Apply<FrailPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Downside"].BaseValue, this.Owner.Creature, this);
        }
    }
}
