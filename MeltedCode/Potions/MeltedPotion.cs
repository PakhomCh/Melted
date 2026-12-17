using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Melted.MeltedCode.Character;
using Melted.MeltedCode.Extensions;

namespace Melted.MeltedCode.Potions;

[Pool(typeof(MeltedPotionPool))]
public abstract class MeltedPotion : CustomPotionModel
{
	public override string? CustomPackedImagePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();
	public override string? CustomPackedOutlinePath =>
		$"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}