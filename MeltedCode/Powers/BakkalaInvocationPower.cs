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
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Powers;

namespace Melted.MeltedCode.Powers{


public sealed class BakkalaInvocationPower : MeltedPower
    {
        public override PowerType Type => PowerType.None;

        public override PowerStackType StackType => PowerStackType.None;

        public override async Task AfterSideTurnStartLate(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
        {
            if (!participants.Contains(this.Owner))
            {
                return;
            }
            Flash();
            await Cmd.CustomScaledWait(0.2f, 0.4f);
            await PowerCmd.Remove(this);
        }

    }
}