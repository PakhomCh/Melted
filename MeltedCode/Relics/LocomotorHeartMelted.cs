using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using Melted.MeltedCode.Powers;

namespace Melted.MeltedCode.Relics;

public sealed class LocomotorHeartMelted : MeltedRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override async Task AfterRoomEntered(AbstractRoom room)
    {
        if (room is CombatRoom)
        {
            Flash();
            int steam_gained = this.Owner.Creature.CurrentHp / 2;
            await PowerCmd.Apply<SteamPower>(new ThrowingPlayerChoiceContext(), this.Owner.Creature, steam_gained, this.Owner.Creature, null);
        }
    }
}
