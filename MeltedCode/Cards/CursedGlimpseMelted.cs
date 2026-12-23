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
	
    public class CursedGlimpseMelted() : MeltedCard(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Move)];

        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            //await PowerCmd.Apply<AlturumInvocationPower>(choiceContext, this.Owner.Creature, 1, this.Owner.Creature, this);
            //await PowerCmd.Apply<BakkalaInvocationPower>(choiceContext, this.Owner.Creature, 1, this.Owner.Creature, this);
            await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
            await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, cardPlay);
            await PowerCmd.Apply<CursedGlimpsePower>(choiceContext, this.Owner.Creature, 1, this.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars.Block.UpgradeValueBy(3);
        }
    }
}
