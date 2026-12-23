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
using BaseLib.Abstracts;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    public class CiriziteSmithing() : MeltedAttunableCard(0, CardType.Skill, CardRarity.Basic, TargetType.Self), ITranscendenceCard
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new AttunementCurrentVar(0), new AttunementRequiredVar(3)];
		public CardModel GetTranscendenceTransformedCard() => ModelDb.Card<MatterSmithingMelted>();

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {

            if (this.Owner.PlayerCombatState.OrbQueue.Orbs.Count > 0)
            {
                await CreatureCmd.TriggerAnim(this.Owner.Creature, "Cast", this.Owner.Character.CastAnimDelay);
                OrbModel nextOrb = this.Owner.PlayerCombatState.OrbQueue.Orbs.First();
                await OrbCmd.EvokeNext(choiceContext, this.Owner);

                if (await AttunementHelper.TrySpendFullCharge(choiceContext, this, this))
                {
                    await OrbCmd.Channel(choiceContext, nextOrb, this.Owner);
                }
            }
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars["AttunementRequired"].UpgradeValueBy(-2);
        }
    }
}