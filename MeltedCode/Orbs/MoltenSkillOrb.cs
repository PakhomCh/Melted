using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Commands;
using Melted.MeltedCode.Powers;
using Melted.MeltedCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Melted.MeltedCode.Orbs
{
    public class MoltenSkillOrb : CustomOrbModel
    {
        // I prob need this
        // public override string? CustomIconPath => "res://MyMod/images/orbs/poison_orb.png";
        public override bool IncludeInRandomPool => false;

        protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<CiriziteLanternMelted>()];

        // Reuse Dark Orb sounds - practical use of overrides
        public override string? CustomPassiveSfx => "event:/sfx/characters/defect/defect_dark_passive";
        public override string? CustomEvokeSfx => "event:/sfx/characters/defect/defect_dark_evoke";
        public override string? CustomChannelSfx => "event:/sfx/characters/defect/defect_dark_channel";

        public override Node2D? CreateCustomSprite()
        {
            var container = new Node2D();
            // back layer: dark orb (green tint)
            string darkPath = SceneHelper.GetScenePath("orbs/orb_visuals/dark_orb");
            Node2D dark = PreloadManager.Cache.GetScene(darkPath)
                .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
            new MegaSprite(dark.GetNode("SpineSkeleton"))
                .GetAnimationState().SetAnimation("idle_loop");
            container.AddChild(dark);
            // front layer: glass orb (bright green core)
            string glassPath = SceneHelper.GetScenePath("orbs/orb_visuals/dark_orb");
            Node2D glass = PreloadManager.Cache.GetScene(glassPath)
                .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
            new MegaSprite(glass.GetNode("SpineSkeleton"))
                .GetAnimationState().SetAnimation("idle_loop");
            container.AddChild(glass);
            return container;
        }
        private decimal _evokeVal = 1;

        public override Color DarkenedColor => new Color("9001d3");

        public override decimal PassiveVal => ModifyOrbValue(ModifyOrbValue(ModifyOrbValue(ModifyOrbValue(ModifyOrbValue(10m)))));

        public override decimal EvokeVal => _evokeVal;

        public override async Task BeforeTurnEndOrbTrigger(PlayerChoiceContext choiceContext)
        {
            await TriggerPassive(choiceContext, null);
        }

        public override Task Passive(PlayerChoiceContext choiceContext, Creature? target)
        {
            PowerCmd.Apply<SteamPower>(choiceContext, this.Owner.Creature, this.PassiveVal, this.Owner.Creature, null);
            return Task.CompletedTask;
        }

        public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
        {
            await CardPileCmd.AddGeneratedCardToCombat(base.CombatState.CreateCard<CiriziteLanternMelted>(base.Owner), PileType.Hand, base.Owner);
            await Cmd.Wait(0.5f);
            return [this.Owner.Creature];
        }
    }
}