using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;
using Terraria.GameContent.Items;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 堆叠上限提升到 9999（原版多数物品为 999）。挂钩 Item.SetDefaults，
    /// 物品初始化后把 maxStack 改写为 9999；配置关时不动。
    /// </summary>
    [HarmonyPatch]
    public class MaxStackPatch
    {
        private static int _changedCount;
        [HarmonyPatch(typeof(Item), "SetDefaults", new[] { typeof(int), typeof(ItemVariant) })]
        [HarmonyPostfix]
        private static void Postfix_SetDefaults(Item __instance)
        {
            if (!Config.Get("MaxStack", true))
                return;
            // 只提升普通可堆叠物品；任务/关键道具等本身 stack=1 的仍保持原样由原版决定
            if (__instance.maxStack > 1 && __instance.maxStack < 9999)
            {
                __instance.maxStack = 9999;
                if (++_changedCount == 1)
                {
                    Main.NewText("[改善体验] 堆叠上限9999 已生效", 120, 220, 160);
                    TriggerLog.Write("MaxStack", "已将 " + _changedCount + " 类物品堆叠改为9999");
                }
                else if ((_changedCount % 500) == 0)
                    TriggerLog.Write("MaxStack", "已将 " + _changedCount + " 类物品堆叠改为9999");
            }
        }
    }
}
