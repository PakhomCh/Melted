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
// --------------------------------

namespace Melted.MeltedCode.Cards
{
	public class DefendMelted() : MeltedCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
	{
		protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];
		protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];
		protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(3);

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
			await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
		}
	}
}
