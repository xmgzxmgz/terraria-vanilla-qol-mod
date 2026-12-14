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
        private static int _frame;

        [HarmonyPatch(typeof(Player), "UpdateBuffs")]
        [HarmonyPostfix]
        private static void Postfix_UpdateBuffs(Player __instance)
        {
            if (!Config.Get("AutoPiggyBank", true))
                return;
            if (Main.netMode != 0)
                return;
            if (__instance.whoAmI != Main.myPlayer)
                return;
            // 每 30 帧检查一次，避免每帧遍历
            if ((++_frame & 31) != 0)
                return;
            CoinUtils.MoveCoinsToBank(__instance);
        }
    }
}
