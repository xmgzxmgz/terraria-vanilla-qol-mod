using System.Collections.Generic;
using HarmonyLib;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 自动清理垃圾：背包里常见垃圾（凝胶/泥土/石块/木材/沙块/蛛网/泥块/粘土/橡实）
    /// 堆叠达到 500 时自动丢出到脚下（联机时通过原版物品丢弃同步）。
    /// </summary>
    [HarmonyPatch]
    public class AutoTrashPatch
    {
        private const int Threshold = 500;
        private static int _frame;
        private static bool _logged;
        private static readonly Dictionary<int, int> _lastDrop = new Dictionary<int, int>();

        private static readonly int[] Junk =
        {
            ItemID.Gel, ItemID.DirtBlock, ItemID.StoneBlock, ItemID.Wood, ItemID.Cobweb,
            ItemID.SandBlock, ItemID.ClayBlock, ItemID.MudBlock, ItemID.Acorn,
        };

        private static bool IsJunk(int type)
        {
            for (int i = 0; i < Junk.Length; i++)
                if (Junk[i] == type) return true;
            return false;
        }

        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (!Config.Get("AutoTrash", true)) return;
            if (Main.gameMenu) return;
            var p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead) return;
            if (Main.drawingPlayerChat || Main.editSign || Main.editChest || Main.inFancyUI) return;

            int f = ++_frame;
            if (f % 120 != 0) return;

            for (int slot = 10; slot < 50; slot++)
            {
                var it = p.inventory[slot];
                if (it == null || it.IsAir || it.stack < Threshold) continue;
                if (!IsJunk(it.type)) continue;

                int last;
                if (_lastDrop.TryGetValue(it.type, out last) && f - last < 900) continue;
                _lastDrop[it.type] = f;

                int type = it.type, stack = it.stack, prefix = it.prefix;
                try
                {
                    Item.NewItem(p.GetItemSource_InventoryOverflow(), p.Center, type, stack, prefix,
                        velocity: new Vector2(p.direction * 2f, -2f));
                }
                catch { }

                it.TurnToAir();
                if (Main.netMode == 1)
                    NetMessage.SendData(5, -1, -1, null, Main.myPlayer, PlayerItemSlotID.Inventory0 + slot);

                if (!_logged)
                {
                    _logged = true;
                    QolUtil.Log("AutoTrash", "丢弃垃圾 type=" + type + " stack=" + stack);
                    QolUtil.Toast("自动清理垃圾 已生效");
                }
                break;
            }
        }
    }
}
