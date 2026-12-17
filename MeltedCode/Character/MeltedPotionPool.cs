using BaseLib.Abstracts;
using Melted.MeltedCode.Extensions;
using Godot;

namespace Melted.MeltedCode.Character;

public class MeltedPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => Melted.Color;
    

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}