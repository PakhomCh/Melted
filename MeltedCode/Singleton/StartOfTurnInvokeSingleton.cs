using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Powers;
using Melted.MeltedCode.Utils;

namespace Melted.MeltedCode.Singleton
{
    public class StartOfTurnInvokeSingleton() : CustomSingletonModel(HookType.Combat)
    {
		public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
        {
            if (player.Creature.IsDead)
            {
                return;
            }
            

            List<CardModel> possibleInvocations = [];
            if (player.Creature.HasPower<AlturumInvocationPower>())
            {
                possibleInvocations.Add(player.Creature.CombatState.CreateCard<AlturumInvocationMelted>(player));
            }
            if (player.Creature.HasPower<BakkalaInvocationPower>())
            {
                possibleInvocations.Add(player.Creature.CombatState.CreateCard<BakkalaInvocationMelted>(player));
            }
            if (player.Creature.HasPower<CayariInvocationPower>())
            {
                possibleInvocations.Add(player.Creature.CombatState.CreateCard<CayariInvocationMelted>(player));
            }
            if (player.Creature.HasPower<DovokaInvocationPower>())
            {
                possibleInvocations.Add(player.Creature.CombatState.CreateCard<DovokaInvocationMelted>(player));
            }
            if (player.Creature.HasPower<EoxInvocationPower>())
            {
                possibleInvocations.Add(player.Creature.CombatState.CreateCard<EoxInvocationMelted>(player));
            }

            if (possibleInvocations.Any()) // check if list has any elements
            {
                CardSelectorPrefs prefs = new(MeltedSelection.ToInvoke, 1);
                IEnumerable<CardModel> chosenInvocations = await CardSelectCmd.FromSimpleGrid(choiceContext, possibleInvocations, player, prefs);
                if (chosenInvocations != null)
                {
                    foreach (CardModel item in chosenInvocations)
                    {
                        await ((IChoosable)item).OnChosen(choiceContext);
                    }
                }
            }
        }
    }
}