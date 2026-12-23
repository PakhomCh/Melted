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
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Combat;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models.CardPools;
// --------------------------------

namespace Melted.MeltedCode.Cards
{
    [Pool(typeof(TokenCardPool))]
    public class MoltenShellMelted() : MeltedCard(-1, CardType.Skill, CardRarity.Token, TargetType.None)
	{
        public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable];
		protected override IEnumerable<DynamicVar> CanonicalVars => [new BlockVar(5, ValueProp.Unpowered), new DamageVar(6, ValueProp.Unpowered)];
		protected override void OnUpgrade() 
        { 
            this.DynamicVars.Block.UpgradeValueBy(3);
            this.DynamicVars.Damage.UpgradeValueBy(3);
        }

        public static async Task<MeltedCard?> CreateInHand(Player owner, ICombatState combatState, Player? creator = null)
        {
            return (await CreateInHand(owner, 1, combatState, creator)).FirstOrDefault();
        }

        public static async Task<IEnumerable<MeltedCard>> CreateInHand(Player owner, int count, ICombatState combatState, Player? creator = null)
        {
            if (count == 0)
            {
                return Array.Empty<MeltedCard>();
            }
            if (CombatManager.Instance.IsOverOrEnding)
            {
                return Array.Empty<MeltedCard>();
            }
            List<MeltedCard> molten_shells = new List<MeltedCard>();
            for (int i = 0; i < count; i++)
            {
                molten_shells.Add(combatState.CreateCard<MoltenShellMelted>(owner));
            }
            await CardPileCmd.AddGeneratedCardsToCombat(molten_shells, PileType.Hand, creator ?? owner);
            return molten_shells;
        }


        public override bool HasTurnEndInHandEffect => true;

		protected override async Task OnTurnEndInHand(PlayerChoiceContext choiceContext)
		{
			if (CombatState is null)
            {
                return;
            }

            await CreatureCmd.GainBlock(this.Owner.Creature, this.DynamicVars.Block, null);

            IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
            if (hittableEnemies.Count != 0)
            {
                Creature target = this.Owner.RunState.Rng.CombatTargets.NextItem(hittableEnemies);
                await CreatureCmd.Damage(choiceContext, target, base.DynamicVars.Damage, this, null);
            }
		}
	}
}