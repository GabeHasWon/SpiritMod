using Terraria.Localization;
using Terraria.ModLoader;

namespace SpiritReforged.Common.ModCompat.LocalizationTools;

/// <summary>
/// Helper class for gendering support. Only works for Russian through tRU at the moment. Backported from Spirit Reforged.
/// </summary>
internal class RussianGendering : ModSystem
{
	private static Mod tru;
	public override void Load()
	{
		ModLoader.TryGetMod("CalamityRuTranslate", out tru);
	}

	public static string GetGender(int id) => tru != null && tru.Call("GetItemGender", id) is string gender ? gender : "";

	public override bool IsLoadingEnabled(Mod mod) => ModLoader.HasMod("CalamityRuTranslate") && Language.ActiveCulture.Name == "ru-RU";
}