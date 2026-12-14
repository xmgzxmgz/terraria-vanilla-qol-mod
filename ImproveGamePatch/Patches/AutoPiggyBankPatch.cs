using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 自动存钱：每次拾取金币（钱包槽 50-53）时自动转入随身猪猪罐。
    /// 复用 Content.CoinUtils。联机下仅本地视觉，金币实际仍在背包，避免同步问题故仅单机生效。
    /// </summary>
    [HarmonyPatch]
    public class AutoPiggyBankPatch
    {
        private static bool _logged;
        private static int _frame;

        [HarmonyPatch(typeof(Player), "UpdateBuffs")]
        [HarmonyPostfix]
        private static void Postfix_UpdateBuffs(Player __instance)
        {
            if (!Config.Get("AutoPiggyBank", true))
                return;
            if (__instance.whoAmI != Main.myPlayer)
                return;
            // 每 30 帧检查一次，避免每帧遍历
            if ((++_frame & 31) != 0)
                return;
            int moved = CoinUtils.MoveCoinsToBank(__instance);
            if (moved > 0)
            {
                TriggerLog.Write("AutoPiggyBank", "存入 " + moved + " 枚钱币 (netMode=" + Main.netMode + ")");
                if (!_logged)
                {
                    _logged = true;
                    Main.NewText("[改善体验] 自动存钱已生效", 120, 220, 160);
                }
            }
        }
    }
}
