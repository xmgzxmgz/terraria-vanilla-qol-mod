using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 扩大拾取范围：把玩家的拾取判定半径加大（约 26 格）。
    /// 纯本地判定，联机时物品还是走原版拾取/同步流程。
    /// </summary>
    [HarmonyPatch]
    public class PickupRangePatch
    {
        private static bool _logged;

        [HarmonyPatch(typeof(Player), "GetItemGrabRange", new[] { typeof(WorldItem) })]
        [HarmonyPostfix]
        private static void Postfix_GrabRange(Player __instance, ref int __result)
        {
            if (!Config.Get("PickupRange", true)) return;
            if (__instance == null || __instance.whoAmI != Main.myPlayer) return;
            __result += 420;
            if (!_logged)
            {
                _logged = true;
                QolUtil.Log("PickupRange", "拾取范围 +420");
            }
        }
    }
}
