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
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class CurseAttunementMelted() : MeltedCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("DrawUnplayable", 1), new DynamicVar("DrawPlayable", 2)];
		protected override void OnUpgrade() => this.DynamicVars["DrawUnplayable"].UpgradeValueBy(1);

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            // Draw playable
            for (int i = 0; i < this.DynamicVars["DrawPlayable"].BaseValue; i++){
                CardPile pile = PileType.Draw.GetPile(Owner);
                var cardModels = pile.Cards.Where((CardModel c) => c.Keywords.Contains(CardKeyword.Unplayable) ? false : true).ToList();
                if (cardModels.Any())
                {
                    CardModel card = cardModels.TakeRandom(1, this.Owner.RunState.Rng.CombatCardSelection).FirstOrDefault();
                    
                    if (card != null)
                    {
                        await CardPileCmd.Add(card, PileType.Hand);
                    }
                }
            }
            // Draw unplayable
            for (int i = 0; i < this.DynamicVars["DrawUnplayable"].BaseValue; i++){
                CardPile pile = PileType.Draw.GetPile(Owner);
                var cardModels = pile.Cards.Where((CardModel c) => c.Keywords.Contains(CardKeyword.Unplayable)).ToList();
                if (cardModels.Any())
                {
                    CardModel card = cardModels.TakeRandom(1, this.Owner.RunState.Rng.CombatCardSelection).FirstOrDefault();
                    
                    if (card != null)
                    {
                        await CardPileCmd.Add(card, PileType.Hand);
                    }
                }
            }
        }
    }
}
