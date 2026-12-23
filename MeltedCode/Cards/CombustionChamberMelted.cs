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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Extensions;
using Melted.MeltedCode.Powers;
using MegaCrit.Sts2.Core.Models.Powers;
using Melted.MeltedCode.Orbs;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    
public class CombustionChamberMelted() : MeltedCard(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Slots", 1)];
		protected override void OnUpgrade() => this.DynamicVars["Slots"].UpgradeValueBy(1);
		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "PowerUp", this.Owner.Character.PowerUpAnimDelay);
            await OrbCmd.AddSlots(this.Owner, this.DynamicVars["Slots"].IntValue);
            await OrbCmd.Channel<MoltenPowerOrb>(choiceContext, this.Owner);
        }
    }
}