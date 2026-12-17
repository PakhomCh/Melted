using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;
using Melted.MeltedCode.Utils;

namespace Melted.MeltedCode.UI
{
    [GlobalClass]
    public partial class MeltedAttunementCounter : Control
    {
        private NCard? _cardNode;

        private Label? _label;

        private CardModel? _lastCard;
        private decimal _lastCurrent = -1;

        public void SetCardNode(NCard cardNode)
        {
            _cardNode = cardNode;
        }

        public override void _Ready()
        {
            SetMouseFilterRecursive(this, MouseFilterEnum.Ignore);

            _label = GetNodeOrNull<Label>("Label");

            Refresh(force: true);
        }

        public override void _Process(double delta)
        {
            Refresh(force: false);
        }

        private void Refresh(bool force)
        {
            CardModel? card = _cardNode?.Model;

            if (card == null || !AttunementHelper.HasAttunement(card))
            {
                Visible = false;
                _lastCard = null;
                return;
            }

            decimal current = AttunementHelper.GetCurrent(card);

            if (!force && card == _lastCard && current == _lastCurrent)
                return;

            _lastCard = card;
            _lastCurrent = current;

            Visible = true;

            if (_label != null)
                _label.Text = $"{current:0}";

        }

        private static void SetMouseFilterRecursive(Node node, MouseFilterEnum mouseFilter)
        {
            if (node is Control control)
                control.MouseFilter = mouseFilter;

            foreach (Node child in node.GetChildren())
                SetMouseFilterRecursive(child, mouseFilter);
        }
    }

    [HarmonyPatch(typeof(NCard), nameof(NCard._Ready))]
    public static class NCardReadyChargeMeterPatch
    {
        private const string ScenePath =
            "res://Melted/scenes/MeltedAttunementCounter.tscn";

        [HarmonyPostfix]
        public static void Postfix(NCard __instance)
        {
            if (__instance.GetNodeOrNull<MeltedAttunementCounter>(
                    nameof(MeltedAttunementCounter)) != null)
            {
                return;
            }

            PackedScene scene = GD.Load<PackedScene>(ScenePath);
            MeltedAttunementCounter meter =
                scene.Instantiate<MeltedAttunementCounter>();

            meter.Name = nameof(MeltedAttunementCounter);
            meter.SetCardNode(__instance);

            meter.MouseFilter = Control.MouseFilterEnum.Ignore;
            meter.Position = new Vector2(-133, -95);
            meter.ZIndex = 0;
            meter.ZAsRelative = true;

            __instance.AddChild(meter);
        }
    }
}