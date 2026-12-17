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
	public class CayariInvocationMelted() : MeltedCard(-1, CardType.Skill, CardRarity.Curse, TargetType.Self), IChoosable
    {

        protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Downside", 1), new DynamicVar("Power", 1)];

        public async Task OnChosen(PlayerChoiceContext choiceContext)
        {
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
            
            // From Mighty Shield, Adds status card.
            for (int i = 0; i < this.DynamicVars["Downside"].BaseValue; i ++)
            {
                CardModel card = this.Owner.Creature.CombatState.CreateCard<Injury>(this.Owner);
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Draw, this.Owner, CardPilePosition.Random));
            }
            /*
            // From Transfigure, Adds replay to a card.
            IEnumerable<CardModel> cardToAddReplay = await CardSelectCmd.FromHand(choiceContext, this.Owner, new CardSelectorPrefs(this.SelectionScreenPrompt, 1), null, this);
            foreach (CardModel item in cardToAddReplay)
            {
                
                item.BaseReplayCount += this.DynamicVars["Power"].IntValue;
            }
            */
            CardPile pile = PileType.Hand.GetPile(this.Owner);
            CardModel cardToAddReplay = this.Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
            if (cardToAddReplay != null)
            {
                cardToAddReplay.BaseReplayCount += this.DynamicVars["Power"].IntValue;
                CardCmd.Preview(cardToAddReplay);
            }
        }
    }
}
