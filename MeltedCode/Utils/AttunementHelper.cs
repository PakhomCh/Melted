using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Melted.MeltedCode.Cards;

namespace Melted.MeltedCode.Utils
{
    public static class AttunementHelper
    {

        public static bool HasAttunement(CardModel card)
            => card != null && card.Tags.Contains(MeltedCardTags.Attuning);

        public static decimal GetCurrent(CardModel card)
            => card.DynamicVars.AttunementCurrent().BaseValue;

        public static decimal GetRequired(CardModel card)
            => card.DynamicVars.AttunementRequired().BaseValue;

        public static bool IsFull(CardModel card)
        {
            if (!HasAttunement(card))
                return false;

            return GetCurrent(card) >= GetRequired(card);
        }

        public static void Initialize(CardModel card)
        {
            if (!HasAttunement(card))
                return;

            SetCurrent(card, 0);
        }

        public static void Empty(CardModel card)
        {
            if (!HasAttunement(card))
                return;

            SetCurrent(card, 0);
        }

        public static void Attune(CardModel card, decimal amount)
        {
            if (!HasAttunement(card) || amount <= 0)
                return;
            
            var current = card.DynamicVars.AttunementCurrent();
            
            MainFile.Logger.Info("Previous attunement: " + current.ToString()); // Delete later
            MainFile.Logger.Info("Adding " + amount); // Delete later
            if (amount != 0)
                current.UpgradeValueBy(amount);
        }

        public static async Task<bool> TrySpendFullCharge(
            PlayerChoiceContext choiceContext,
            CardModel card,
            AbstractModel? causedBy = null)
        {
            if (!IsFull(card))
            {
                MainFile.Logger.Info("Card Not Attuned enough"); // Delete later
                return false;
            }
            decimal spent = GetCurrent(card);

            if (spent <= 0)
            {
                MainFile.Logger.Info("Trying to spend less than 1 attunement"); // Delete later
                return false;
            }
            Empty(card);
            
            MainFile.Logger.Info("Attunement emptied"); // Delete later
            Player? owner = card.Owner;
            /*
            if (owner != null)
            {
                await MeltedHooks.OnChargeSpent(
                    owner.Creature.CombatState,
                    choiceContext,
                    owner,
                    card,
                    spent,
                    causedBy);
            }
            */
            return true;
        }

        public static void SetCurrent(CardModel card, decimal value)
        {
            if (!HasAttunement(card))
                return;

            decimal clamped = Math.Max(0, value);
            var current = card.DynamicVars.AttunementCurrent();
            decimal delta = clamped - current.BaseValue;

            if (delta != 0)
                current.UpgradeValueBy(delta);
        }

        public static void AttuneAll(Player owner, decimal amount)
        {
            if (owner == null || amount <= 0)
                return;

            foreach (CardModel card in GetAllRelevantCombatCards(owner))
                Attune(card, amount);
        }

        public static void InitializeAll(Player owner)
        {
            if (owner == null)
                return;

            foreach (CardModel card in GetAllRelevantCombatCards(owner))
                Initialize(card);
        }

        public static IEnumerable<CardModel> GetAllRelevantCombatCards(Player owner)
        {
            HashSet<CardModel> seen = new();

            foreach (CardModel card in ReadPile(PileType.Hand.GetPile(owner)))
                if (seen.Add(card))
                    yield return card;

            foreach (CardModel card in ReadPile(PileType.Draw.GetPile(owner)))
                if (seen.Add(card))
                    yield return card;

            foreach (CardModel card in ReadPile(PileType.Discard.GetPile(owner)))
                if (seen.Add(card))
                    yield return card;
        }

        private static IEnumerable<CardModel> ReadPile(CardPile pile)
        {
            foreach (CardModel card in pile.Cards)
            {
                if (HasAttunement(card))
                    yield return card;
            }
        }
        
        public static decimal CountRemovableCharge(Player? owner, CardModel? extraCard = null)
        {
            decimal total = 0;
            HashSet<CardModel> seen = new();

            if (owner != null)
            {
                foreach (CardModel card in GetAllRelevantCombatCards(owner))
                {
                    if (!seen.Add(card))
                        continue;

                    total += GetCurrent(card);
                }
            }

            if (extraCard != null && HasAttunement(extraCard) && seen.Add(extraCard))
                total += GetCurrent(extraCard);

            return total;
        }
    }
}
