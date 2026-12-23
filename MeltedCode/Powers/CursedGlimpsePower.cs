using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Orbs;
using Melted.MeltedCode.Powers;

namespace Melted.MeltedCode.Powers
{

    
public sealed class CursedGlimpsePower : MeltedPower
    {
        public override PowerType Type => PowerType.Buff;

        public override PowerStackType StackType => PowerStackType.Counter;

        public override CardLocation ModifyCardPlayResultLocation(CardModel card, bool isAutoPlay, ResourceInfo resources, CardLocation location)
        {
            if (card.Owner.Creature != this.Owner)
            {
                return location;
            }
            if (location.pileType != PileType.Discard)
            {
                return location;
            }
            location.pileType = PileType.Exhaust;
            return location;
        }

        public override async Task AfterModifyingCardPlayResultLocation(CardModel card, CardLocation location)
        {
            if (card.Owner.Creature == this.Owner)
            {
                HookPlayerChoiceContext context = new(this, LocalContext.NetId ?? 0, CombatState, GameActionType.Combat);
                Flash();
                await PowerCmd.Decrement(this);
                switch (card.Type)
                {
                    case CardType.Attack:
                        await OrbCmd.Channel<MoltenAttackOrb>(context, card.Owner);
                        break;
                    case CardType.Skill:
                        await OrbCmd.Channel<MoltenSkillOrb>(context, card.Owner);
                        break;
                    case CardType.Power:
                        await OrbCmd.Channel<MoltenPowerOrb>(context, card.Owner);
                        break;
                }
                
            }
        }

        public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
        {
            if (participants.Contains(this.Owner))
            {
                await PowerCmd.Remove(this);
            }
        }

    }
}