using System.Collections.Generic;
using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;
using Terraria.ID;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 连锁砍树：砍断一棵树的任意一格，整棵树的树干/树冠一起掉。
    /// 联机时逐格发 msg17(0)，由服务端执行并同步给所有人。
    /// </summary>
    [HarmonyPatch]
    public class TreeChopPatch
    {
        private static bool _isChopping;
        private static bool _sawTree;

        private static readonly int[] Dx = { 0, 1, 0, -1 };
        private static readonly int[] Dy = { -1, 0, 1, 0 };

        private static bool IsTreeTile(ushort type)
        {
            return TileID.Sets.IsATreeTrunk[type] || type == 323 || TileID.Sets.CountsAsGemTree[type];
        }

        [HarmonyPatch(typeof(Player), nameof(Player.PickTile))]
        [HarmonyPrefix]
        private static void Prefix_PickTile(int x, int y)
        {
            _sawTree = false;
            if (_isChopping) return;
            if (!Config.Get("TreeChop", true)) return;
            if (!WorldGen.InWorld(x, y, 1)) return;

            var tile = Main.tile[x, y];
            if (tile == null || !tile.active()) return;
            if (!IsTreeTile(tile.type)) return;
            _sawTree = true;
        }

        [HarmonyPatch(typeof(Player), nameof(Player.PickTile))]
        [HarmonyPostfix]
        private static void Postfix_PickTile(int x, int y)
        {
            if (_isChopping || !_sawTree) return;
            var tile = Main.tile[x, y];
            if (tile != null && tile.active()) return;
            _sawTree = false;

            var found = new HashSet<ulong>();
            var q = new Queue<int>();
            for (int d = 0; d < 4; d++)
                q.Enqueue((x + Dx[d]) << 16 | ((y + Dy[d]) & 0xFFFF));

            while (q.Count > 0 && found.Count < 400)
            {
                int packed = q.Dequeue();
                int tx = packed >> 16;
                int ty = (short)(packed & 0xFFFF);
                if (!WorldGen.InWorld(tx, ty, 1)) continue;
                var t = Main.tile[tx, ty];
                if (t == null || !t.active() || !IsTreeTile(t.type)) continue;

                ulong key = (ulong)tx << 32 | (uint)ty;
                if (!found.Add(key)) continue;
                for (int d = 0; d < 4; d++)
                    q.Enqueue((tx + Dx[d]) << 16 | ((ty + Dy[d]) & 0xFFFF));
            }

            if (found.Count == 0) return;

            _isChopping = true;
            try
            {
                foreach (var key in found)
                {
                    int tx = (int)(key >> 32);
                    int ty = (int)(key & 0xFFFFFFFF);
                    QolUtil.KillTileAt(tx, ty, false);
                }
            }
            finally { _isChopping = false; }

            QolUtil.Toast("连锁砍树：" + found.Count + " 格");
            QolUtil.Log("TreeChop", "砍掉 " + found.Count + " 格 @" + x + "," + y);
        }
    }
}
