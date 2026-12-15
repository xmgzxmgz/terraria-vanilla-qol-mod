namespace CreateWandPatch.Content
{
	/// <summary>
	/// 创造魔杖的物品 ID。
	/// 1.4.6.2 中 ItemID.Count = 6196（有效 ID 0..6195），且 6147 已被原版物品 GiantTiki 占用；
	/// 旧版 1.4.5.8 的 6147 是空位，故旧补丁直接覆盖 6147 会与 1.4.6.2 原版物品冲突
	/// （未注入的联机队友看到 6147 会显示成原版 GiantTiki）。
	/// 这里改用 1.4.6.2 的真空位 6196（= ItemID.Count），由 ItemIdCompatBootstrap 扩容 Count → 6197 及各数组。
	/// </summary>
	public static class CreateWandIds
	{
		/// <summary>1.4.6.2 第一个空位物品 ID（ItemID.Count=6196）。属性与贴图由 SetDefaults / TextureAssets 提供。</summary>
		public const int ItemType = 6196;

		/// <summary>当魔杖在某环境下被置为空气时，用原版物品做数值与贴图模板再改回 type。</summary>
		public const int FallbackTemplateItem = 213;
	}
}
