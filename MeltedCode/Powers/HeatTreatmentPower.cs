using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Powers;

namespace Melted.MeltedCode.Powers
{
public sealed class HeatTreatmentPower : MeltedPower
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Counter;

        public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
        {
            if (!(amount == 0m) && power.GetTypeForAmount(amount) == PowerType.Buff && power.Owner == this.Owner && !(power is ITemporaryPower))
            {
                Flash();
                IReadOnlyList<Creature> hittableEnemies = this.CombatState.HittableEnemies;
                if (hittableEnemies.Count != 0)
                {
                    Creature target = this.Owner.Player.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
                    await CreatureCmd.Damage(choiceContext, target, this.Amount, ValueProp.Unpowered, this.Owner);
                }
            }
        }

    }
}