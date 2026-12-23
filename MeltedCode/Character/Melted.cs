using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Melted.MeltedCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using Melted.MeltedCode.Cards;
using Melted.MeltedCode.Relics;

namespace Melted.MeltedCode.Character;
public class Melted : PlaceholderCharacterModel
{
    public const string CharacterId = "Melted";
    
    public static readonly Color Color = new("c4ac6d");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 60;
    public override int BaseOrbSlotCount => 2;
    
    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<StrikeMelted>(),
        ModelDb.Card<StrikeMelted>(),
        ModelDb.Card<StrikeMelted>(),
        ModelDb.Card<StrikeMelted>(),
        ModelDb.Card<StrikeMelted>(),
        ModelDb.Card<DefendMelted>(),
        ModelDb.Card<DefendMelted>(),
        ModelDb.Card<DefendMelted>(),
        ModelDb.Card<DefendMelted>(),
        ModelDb.Card<CiriziteSmithing>(),
        ModelDb.Card<CursedGlimpseMelted>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<LocomotorHeartMelted>()
    ];
    
    public override CardPoolModel CardPool => ModelDb.CardPool<MeltedCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<MeltedRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<MeltedPotionPool>();
    
    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets. 
        These are just some of the simplest assets, given some placeholders to differentiate your character with. 
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon
    {
        get
        {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }
    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "map_marker_char_name.png".CharacterUiPath();
}