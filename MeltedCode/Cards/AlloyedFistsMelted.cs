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
using MegaCrit.Sts2.Core.Entities.Players;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    
public class AlloyedFistsMelted() : MeltedCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(15, ValueProp.Move)];
        protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(5);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            ArgumentNullException.ThrowIfNull(cardPlay.Target);
            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }

        public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
        {
            if (creator != this.Owner)
            {
                return Task.CompletedTask;
            }
            if (card.Owner != this.Owner)
            {
                return Task.CompletedTask;
            }
            if (card.CanonicalKeywords.Contains(CardKeyword.Unplayable))
            {
                this.EnergyCost.AddThisCombat(-1);
                return Task.CompletedTask;
            }
            return Task.CompletedTask;
        }
    }
}