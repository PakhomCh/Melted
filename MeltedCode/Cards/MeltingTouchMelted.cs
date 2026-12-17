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
using MegaCrit.Sts2.Core.Extensions;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    
public class MeltingTouchMelted() : MeltedCard(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move)];
        protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);
            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
            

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