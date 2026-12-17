using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Melted.MeltedCode.Utils;

namespace Melted.MeltedCode.Cards
{
	public abstract class MeltedAttunableCard(int cost, CardType type, CardRarity rarity, TargetType target) : 
    MeltedCard(cost, type, rarity, target)
    {
        protected override IEnumerable<DynamicVar> CanonicalVars => [new AttunementCurrentVar(0)];
    protected override HashSet<CardTag> CanonicalTags => [MeltedCardTags.Attuning];
        protected override bool ShouldGlowGoldInternal => AttunementHelper.IsFull(this);
        public override async Task BeforeCardPlayed(CardPlay cardPlay)
        {
            if (cardPlay.Card.Owner == this.Owner && this.Pile.Type == PileType.Hand)
            {
                int energySpent = cardPlay.Card.EnergyCost.GetResolved();
                AttunementHelper.Attune(this, energySpent);
                MainFile.Logger.Info("Card attuned for " + energySpent.ToString()); // Delete later
            }
        }
    }
}