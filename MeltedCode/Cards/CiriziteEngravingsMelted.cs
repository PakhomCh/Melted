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
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Models;
using Melted.MeltedCode.Powers;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class CiriziteEngravingsMelted() : MeltedCard(-1, CardType.Skill, CardRarity.Common, TargetType.None)
	{
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable, CardKeyword.Ethereal];
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("CiriziteEngravingsPowerAB", 1)];
		protected override void OnUpgrade()
        {
            RemoveKeyword(CardKeyword.Ethereal);
        }
        
        public override async Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
        {
            if (card != this)
            {
                return;
            }
            await PowerCmd.Apply<CiriziteEngravingsPowerA>(choiceContext, this.Owner.Creature, this.DynamicVars["CiriziteEngravingsPowerAB"].BaseValue, this.Owner.Creature, this);
            await PowerCmd.Apply<CiriziteEngravingsPowerB>(choiceContext, this.Owner.Creature, this.DynamicVars["CiriziteEngravingsPowerAB"].BaseValue, this.Owner.Creature, this);
        }
	}
}