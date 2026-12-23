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
using MegaCrit.Sts2.GameInfo.Objects;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    
public class HorrorOfTheLampMelted() : MeltedAttunableCard(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
	{
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(40, ValueProp.Move), new AttunementCurrentVar(0), new AttunementRequiredVar(12)];
		protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(10);
        }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            if (await AttunementHelper.TrySpendFullCharge(choiceContext, this, this))
            {
                ArgumentNullException.ThrowIfNull(cardPlay.Target);
                await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                    .FromCard(this, cardPlay)
                    .Targeting(cardPlay.Target)
                    .WithHitFx(VfxCmd.slashPath)
                    .Execute(choiceContext);
            }
        }
	}
}