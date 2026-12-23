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
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.CardSelection;
using Melted.MeltedCode.Utils;
using MegaCrit.Sts2.Core.Models;
using Melted.MeltedCode.Orbs;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    public class MatterSmithingMelted() : MeltedAttunableCard(0, CardType.Skill, CardRarity.Ancient, TargetType.Self)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new AttunementCurrentVar(0), new AttunementRequiredVar(6)];

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);

            if (this.Owner.PlayerCombatState.OrbQueue.Orbs.Count > 0)
            {
                foreach(OrbModel nextOrb in this.Owner.PlayerCombatState.OrbQueue.Orbs)
                {
                    await OrbCmd.EvokeNext(choiceContext, this.Owner);
                    await OrbCmd.Channel(choiceContext, nextOrb, this.Owner);
                }
            }

            if (await AttunementHelper.TrySpendFullCharge(choiceContext, this, this))
            {
                foreach (CardModel card in PileType.Hand.GetPile(this.Owner).Cards.Where((CardModel c) => c.IsUpgradable))
                {
                    if (card is CiriziteSpearMelted || card is CiriziteLanternMelted || card is CirizitePlatesMelted)
                    CardCmd.Upgrade(card);
                }
            }
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars["AttunementRequired"].UpgradeValueBy(-3);
        }
    }
}