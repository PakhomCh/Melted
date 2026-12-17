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
using Melted.MeltedCode.Utils;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
	
    public class CollectAirMelted() : MeltedAttunableCard(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8, ValueProp.Move), new AttunementCurrentVar(0), new AttunementRequiredVar(2)];
		protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(2);
        }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            AttackCommand attackCommand = await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);

            if (await AttunementHelper.TrySpendFullCharge(choiceContext, this, this))
            {
                MainFile.Logger.Info("Attuned card played.");
                await PowerCmd.Apply<SteamPower>(choiceContext, this.Owner.Creature, attackCommand.Results.SelectMany((List<DamageResult> r) => r).Sum((DamageResult r) => r.TotalDamage + r.OverkillDamage) * 2, this.Owner.Creature, this);
            }
        }
	}
}
