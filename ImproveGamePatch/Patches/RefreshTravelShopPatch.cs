using HarmonyLib;
using ImproveGamePatch.Content;
using ImproveGamePatch.UI;
using Microsoft.Xna.Framework.Input;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 旅行商人快速刷新：按 T 立即重新生成旅行商人库存（等效每日刷新）。
    /// 单机生效；联机服务端库存由服务端管理，本地刷新仅作预览，避免不同步故联机禁用。
    /// </summary>
    [HarmonyPatch]
    public class RefreshTravelShopPatch
    {
        private static KeyboardState _last;

        [HarmonyPatch(typeof(Main), "Update", new[] { typeof(Microsoft.Xna.Framework.GameTime) })]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            var kb = ControlPanel.Kb;
            bool pressed = kb.IsKeyDown(Keys.T) && !_last.IsKeyDown(Keys.T);
            _last = kb;

            if (!pressed)
                return;
            if (!Config.Get("RefreshTravelShop", true))
                return;
            if (Main.netMode != 0 || Main.gameMenu || Main.drawingPlayerChat)
                return;

            Chest.SetupTravelShop();
            Main.NewText("[改善体验] 旅行商人库存已刷新", 120, 220, 160);
        }
    }
}
