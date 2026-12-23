using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Powers;
using Melted.MeltedCode.Utils;

namespace Melted.MeltedCode.Cards
{
    [Pool(typeof(TokenCardPool))]
    public class CiriziteSpearMelted() : MeltedCard(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7, ValueProp.Move), new DynamicVar("DamageIncrease", 4)];
		protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(3);
            this.DynamicVars["DamageIncrease"].UpgradeValueBy(1);
        }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            AttackCommand attackCommand = await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

            await PowerCmd.Apply<CiriziteSpearPower>(choiceContext, cardPlay.Target, this.DynamicVars["DamageIncrease"].BaseValue, this.Owner.Creature, this);
        }
	}
}