using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 无限弹药：拦截 Player.PickAmmo，把 dontConsume 置为 true，
    /// 使发射弹药时不从背包扣除。仅影响本地玩家后排，服务端同步由原版链处理。
    /// </summary>
    [HarmonyPatch]
    public class InfiniteAmmoPatch
    {
        [HarmonyPatch(typeof(Player), "PickAmmo")]
        [HarmonyPrefix]
        private static void Prefix_PickAmmo(Player __instance, ref bool dontConsume)
        {
            if (!Config.Get("InfiniteAmmo", true))
                return;
            if (__instance.whoAmI != Main.myPlayer)
                return;
            dontConsume = true;
        }
    }
}
