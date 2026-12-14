using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 死亡不掉落墓碑：拦截 Player.DropTombstone，配置开时直接跳过原方法。
    /// 金币掉落不受影响（那是另一条逻辑）。
    /// </summary>
    [HarmonyPatch]
    public class NoTombstonePatch
    {
        [HarmonyPatch(typeof(Player), "DropTombstone")]
        [HarmonyPrefix]
        private static bool Prefix_DropTombstone()
        {
            bool on = Config.Get("NoTombstone", true);
            if (on) TriggerLog.Write("NoTombstone", "阻止墓碑掉落");
            return !on;
        }
    }
}
