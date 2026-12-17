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
// --------------------------------

namespace Melted.MeltedCode.Cards
{
public class RoughSideMelted() : MeltedCard(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("RoughSidePower", 6)];
        protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
        {
            await PowerCmd.Apply<FracturedHullPower>(choiceContext, this.Owner.Creature, this.DynamicVars["RoughSidePower"].BaseValue, this.Owner.Creature, this);
        }

        protected override void OnUpgrade()
        {
            this.DynamicVars["RoughSidePower"].UpgradeValueBy(2);
        }
    }
}
