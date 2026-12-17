using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 自动钓鱼：手持鱼竿且背包有鱼饵时，自动抛竿；鱼咬钩（ai[1] &lt; 0）自动收竿。
    /// 完全复用原版钓鱼逻辑（和手动点鼠标同一条同步链），联机可用。
    /// </summary>
    [HarmonyPatch]
    public class AutoFishingPatch
    {
        private static bool _castLogged;

        private static bool HasBait(Player p)
        {
            for (int i = 0; i < 58; i++)
            {
                var it = p.inventory[i];
                if (it != null && it.stack > 0 && it.bait > 0) return true;
            }
            return false;
        }

        [HarmonyPatch(typeof(Player), nameof(Player.ItemCheck))]
        [HarmonyPrefix]
        private static void Prefix_ItemCheck(Player __instance)
        {
            if (!Config.Get("AutoFishing", true)) return;
            if (Main.netMode == 2) return;
            if (__instance == null || __instance.whoAmI != Main.myPlayer) return;
            if (!__instance.active || __instance.dead) return;
            if (Main.gameMenu || Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.inFancyUI) return;

            var held = __instance.inventory[__instance.selectedItem];
            if (held == null || held.fishingPole <= 0) return;
            if (!HasBait(__instance)) return;

            Projectile bobber = null;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                var pr = Main.projectile[i];
                if (pr != null && pr.active && pr.owner == __instance.whoAmI && pr.bobber)
                {
                    bobber = pr;
                    break;
                }
            }

            if (bobber == null)
            {
                // 没有鱼漂 → 让原版逻辑抛竿
                __instance.controlUseItem = true;
                if (!_castLogged)
                {
                    _castLogged = true;
                    QolUtil.Log("AutoFishing", "自动抛竿（已持有鱼竿+鱼饵）");
                }
            }
            else if (bobber.ai[0] == 0f && bobber.ai[1] < 0f)
            {
                // 咬钩 → 收竿（原版 ItemCheck_PullFishingBobbers 会发奖）
                __instance.controlUseItem = true;
                QolUtil.Log("AutoFishing", "咬钩收竿");
            }
        }
    }
}
