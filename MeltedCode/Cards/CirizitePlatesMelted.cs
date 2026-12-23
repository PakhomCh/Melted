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
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Melted.MeltedCode.Cards
{
    [Pool(typeof(TokenCardPool))]
	public class CirizitePlatesMelted() : MeltedCard(2, CardType.Power, CardRarity.Token, TargetType.Self)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Plating", 7)];
		protected override void OnUpgrade() => this.DynamicVars["Plating"].UpgradeValueBy(3);
		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "PowerUp", this.Owner.Character.PowerUpAnimDelay);
            await PowerCmd.Apply<PlatingPower>(choiceContext, this.Owner.Creature, this.DynamicVars["Plating"].BaseValue, this.Owner.Creature, this);
        }
    }
}