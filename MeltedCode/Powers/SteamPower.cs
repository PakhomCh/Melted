using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Hooks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Powers;

namespace Melted.MeltedCode.Powers{

      
public sealed class SteamPower : MeltedPower
    {
        public override PowerType Type => PowerType.Buff;
        public override PowerStackType StackType => PowerStackType.Counter;
        public override IEnumerable<HealthBarForecastSegment> GetHealthBarForecastSegments(HealthBarForecastContext context)
        {
            return [new HealthBarForecastSegment(this.Amount, new Color(new Color("aca39e"), 0.7f), HealthBarForecastDirection.InwardFromMaxHp, 0, null, null, HealthBarForecastLeftOriginLayout.Chained, 0, false)];
        }

        public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
        {
            if (this.Amount >= this.Owner.MaxHp && this.Owner.IsPlayer)
            {
                
                Flash();
                await PowerCmd.Remove<SteamPower>(this.Owner);
                await MoltenShellMelted.CreateInHand(this.Owner.Player, 1, this.CombatState);
            }
            return;
        }

    }
}