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
using MegaCrit.Sts2.Core.HoverTips;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class HeavyScalesMelted() : MeltedCard(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];
		protected override void OnUpgrade() => this.DynamicVars.Cards.UpgradeValueBy(1);
		protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<MoltenShellMelted>()];

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
			await MoltenShellMelted.CreateInHand(this.Owner, this.DynamicVars.Cards.IntValue, this.CombatState);
            await CardCmd.Exhaust(choiceContext, this);
		}
	}
}
