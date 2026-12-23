using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Rooms;
using Melted.MeltedCode.Orbs;
using Melted.MeltedCode.Powers;
using Melted.MeltedCode.Utils;

namespace Melted.MeltedCode.Relics;

public sealed class LocomotorHeartMelted : MeltedRelic
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    public override decimal ModifyHandDraw(Player player, decimal count)
    {
        if (player != this.Owner)
        {
            return count;
        }
        if (this.Owner.PlayerCombatState.TurnNumber > 1)
        {
            return count;
        }
        return count + this.DynamicVars.Cards.BaseValue;
    }
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player == this.Owner && this.Owner.PlayerCombatState.TurnNumber <= 1)
        {
            List<CardModel> list = (await CardSelectCmd.FromHand(choiceContext, this.Owner, new CardSelectorPrefs(MeltedSelection.ToMelt, 1), null, this)).ToList();
            foreach (CardModel card in list)
            {
                CardCmd.Exhaust(choiceContext, card);
                switch (card.Type)
                {
                    case CardType.Attack:
                        await OrbCmd.Channel<MoltenAttackOrb>(choiceContext, card.Owner);
                        break;
                    case CardType.Skill:
                        await OrbCmd.Channel<MoltenSkillOrb>(choiceContext, card.Owner);
                        break;
                    case CardType.Power:
                        await OrbCmd.Channel<MoltenPowerOrb>(choiceContext, card.Owner);
                        break;
                }
            }
        }
    }
}
