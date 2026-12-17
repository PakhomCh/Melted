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
public class CiriziteWoundsMelted() : MeltedCard(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
	{
		protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(32, ValueProp.Move)];
		protected override void OnUpgrade()
        {
            this.DynamicVars.Damage.UpgradeValueBy(9);
        }

		protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
		{
            ArgumentNullException.ThrowIfNull(cardPlay.Target);

            await DamageCmd.Attack(this.DynamicVars.Damage.BaseValue)
                .FromCard(this, cardPlay)
                .Targeting(cardPlay.Target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
            
            
            if (cardPlay.Target.IsAlive)
            {
                await PowerCmd.Apply<SteamPower>(choiceContext, this.Owner.Creature, cardPlay.Target.MaxHp - cardPlay.Target.CurrentHp, this.Owner.Creature, this);
            }
        }
	}
}
