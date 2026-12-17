using System.Reflection;
using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;
using Terraria.ID;
using Terraria.UI;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 自动化三件套（都调用原版公开逻辑，联机走正常使用物品同步）：
    ///   AutoHeal   血量低于 45% 自动喝治疗药水（调用 Player.QuickHeal）
    ///   AutoBuff   自动续增益药水（调用 Player.QuickBuff）
    ///   AutoOpenBag 自动打开背包里的 Boss 袋 / 鱼匣 / 草药袋 / 礼袋等
    /// </summary>
    [HarmonyPatch]
    public class AutoUsePatch
    {
        private static int _frame;
        private static bool _healLogged, _buffLogged, _bagLogged;
        private static MethodInfo _tryOpen;

        private static readonly int[] ExtraBags = { 3093, 4345, 4410, 1774, 6142 };

        private static bool IsOpenable(Item it)
        {
            if (it == null || it.IsAir || it.stack <= 0) return false;
            int t = it.type;
            if (ItemID.Sets.BossBag[t] || ItemID.Sets.IsFishingCrate[t]) return true;
            for (int i = 0; i < ExtraBags.Length; i++)
                if (ExtraBags[i] == t) return true;
            return false;
        }

        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (Main.gameMenu) return;
            var p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead) return;
            if (Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.inFancyUI) return;

            int f = ++_frame;

            // 自动喝药
            if (Config.Get("AutoHeal", true) && f % 20 == 0
                && p.statLife < p.statLifeMax2 * 0.45f && p.potionDelay == 0)
            {
                p.QuickHeal();
                if (!_healLogged)
                {
                    _healLogged = true;
                    QolUtil.Log("AutoHeal", "低血量自动喝药");
                    QolUtil.Toast("自动喝药 已生效");
                }
            }

            // 自动续增益
            if (Config.Get("AutoBuff", true) && f % 480 == 0)
            {
                p.QuickBuff();
                if (!_buffLogged)
                {
                    _buffLogged = true;
                    QolUtil.Log("AutoBuff", "自动续增益已检查");
                    QolUtil.Toast("自动续增益 已生效");
                }
            }

            // 自动开袋
            if (Config.Get("AutoOpenBag", true) && f % 20 == 0)
                OpenBags(p);
        }

        private static void OpenBags(Player p)
        {
            if (_tryOpen == null)
                _tryOpen = typeof(ItemSlot).GetMethod("TryOpenContainer", BindingFlags.NonPublic | BindingFlags.Static);
            if (_tryOpen == null) return;

            int opened = 0;
            for (int slot = 0; slot < 50 && opened < 3; slot++)
            {
                var it = p.inventory[slot];
                if (!IsOpenable(it)) continue;

                int ctx = slot < 10 ? ItemSlot.Context.HotbarItem : ItemSlot.Context.InventoryItem;
                try
                {
                    _tryOpen.Invoke(null, new object[] { p.inventory, ctx, slot, p });
                    if (Main.netMode == 1)
                        NetMessage.SendData(5, -1, -1, null, Main.myPlayer, PlayerItemSlotID.Inventory0 + slot);
                    opened++;
                    if (!_bagLogged)
                    {
                        _bagLogged = true;
                        QolUtil.Log("AutoOpenBag", "自动开袋 slot=" + slot + " type=" + it.type);
                        QolUtil.Toast("自动开袋 已生效");
                    }
                }
                catch { }
            }
        }
    }
}
