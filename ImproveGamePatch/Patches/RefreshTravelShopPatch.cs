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

        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (!Config.Get("RefreshTravelShop", true)) { _last = Keyboard.GetState(); return; }
            if (Main.gameMenu || Main.drawingPlayerChat) { _last = Keyboard.GetState(); return; }

            var ks = Keyboard.GetState();
            bool keyDown = ks.IsKeyDown(Keys.T);
            if (keyDown && !_last.IsKeyDown(Keys.T))
            {
                TriggerLog.Write("RefreshTravelShop", "按T刷新商店 netMode=" + Main.netMode);
                if (Main.netMode != 0)
                {
                    Main.NewText("[改善体验] 联机下商店由服务端管理，刷新仅限单机", 255, 180, 80);
                }
                else
                {
                    Chest.SetupTravelShop();
                    Main.NewText("[改善体验] 旅行商人库存已刷新", 120, 220, 160);
                }
            }
            _last = ks;
        }
    }
}
