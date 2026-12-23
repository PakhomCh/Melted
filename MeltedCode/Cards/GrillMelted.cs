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
using Melted.MeltedCode.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using Melted.MeltedCode.Orbs;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class GrillMelted() : MeltedCard(1, CardType.Skill, CardRarity.Uncommon, TargetType.RandomEnemy)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move)];
        protected override void OnUpgrade() => this.DynamicVars.Damage.UpgradeValueBy(3);

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            // Melt a card
            CardModel card = (await CardSelectCmd.FromHand(choiceContext, this.Owner, new CardSelectorPrefs(MeltedSelection.ToMelt, 1), null, this)).FirstOrDefault();
            if (card != null)
            {
                CardCmd.Exhaust(choiceContext, card);
                switch (card.Type)
                {
                    case CardType.Attack:
                        await OrbCmd.Channel<MoltenAttackOrb>(choiceContext, card.Owner);
                        break;
                    case CardType.Skill:
                        await OrbCmd.Channel<MoltenSkillOrb>(choiceContext, card.Owner);
                        break;
                    case CardType.Power:
                        await OrbCmd.Channel<MoltenPowerOrb>(choiceContext, card.Owner);
                        break;
                }
            }
            // Random life loss
            if (card.Keywords.Contains(CardKeyword.Unplayable))
            {
                IReadOnlyList<Creature> hittableEnemies = this.CombatState.HittableEnemies;
                if (hittableEnemies.Count != 0)
                {
                    Creature target = this.Owner.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
                    await CreatureCmd.Damage(choiceContext, target, this.DynamicVars.Damage.BaseValue, ValueProp.Unblockable | ValueProp.Unpowered, null, null, null);
                }
            }
        }
    }
}