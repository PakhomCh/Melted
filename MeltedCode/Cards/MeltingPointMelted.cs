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
using Melted.MeltedCode.Orbs;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class MeltingPointMelted() : MeltedCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(10, ValueProp.Move)];
		protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(4);

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
			await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            await CardCmd.Exhaust(choiceContext, this);
            await OrbCmd.Channel<MoltenSkillOrb>(choiceContext, this.Owner);
		}
	}
}
