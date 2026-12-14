using System;
using System.IO;
using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 无限弹药：拦截 Player.PickAmmo，原版在方法末尾用
    /// "bool flag = dontConsume; if (!flag &amp;&amp; item.consumable) item.stack--" 扣弹。
    /// 这里用 __instance 上的专用字段记录调用前后的弹药槽 stack，Postfix 把被扣的补回去，
    /// 不依赖参数 ref 绑定（dontConsume 在 1.4.6 是按值传参，ref 注入不可靠）。
    /// </summary>
    [HarmonyPatch]
    public class InfiniteAmmoPatch
    {
        private static int _beforeStack;
        private static int _ammoType;
        private static int _slot;
        private static int _triggerCount;

        private static void Log(string s)
        {
            TriggerLog.Write("InfiniteAmmo", s);
        }

        [HarmonyPatch(typeof(Player), "PickAmmo")]
        [HarmonyPrefix]
        private static void Prefix(Player __instance, Item sItem)
        {
            if (!Config.Get("InfiniteAmmo", true)) return;
            if (__instance.whoAmI != Main.myPlayer) return;
            if (sItem == null || sItem.useAmmo <= 0) return;

            // 找当前使用的弹药槽与数量（原版 PickAmmo_PickAmmoItem 用 inventory 遍历）
            _beforeStack = 0; _ammoType = 0; _slot = -1;
            for (int i = 0; i < __instance.inventory.Length; i++)
            {
                Item a = __instance.inventory[i];
                if (a != null && !a.IsAir && a.ammo == sItem.useAmmo && a.stack > 0)
                {
                    _beforeStack = a.stack; _ammoType = a.type; _slot = i;
                    break;
                }
            }
        }

        [HarmonyPatch(typeof(Player), "PickAmmo")]
        [HarmonyPostfix]
        private static void Postfix(Player __instance, Item sItem)
        {
            if (!Config.Get("InfiniteAmmo", true)) return;
            if (__instance.whoAmI != Main.myPlayer) return;
            if (_slot < 0 || _slot >= __instance.inventory.Length) return;

            Item a = __instance.inventory[_slot];
            if (a == null || a.type != _ammoType) return;
            if (a.stack < _beforeStack)
            {
                a.stack = _beforeStack; // 把被扣的补回
                _triggerCount++;
                if ((_triggerCount & 63) == 0)
                    Log("InfiniteAmmo 已补弹 " + _triggerCount + " 次, ammo=" + _ammoType + " slot=" + _slot);
            }
        }
    }
}
