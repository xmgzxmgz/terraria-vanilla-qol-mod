using HarmonyLib;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ID;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 建造工具（全部走 msg17 方块操作，联机可用）：
    ///   F1 一键铺平台（面向方向 60 格，开启“自动铺火把”时每 8 格插火把）
    ///   F2 一键地狱直通车（脚下垂直向下挖 2 格宽 × 120 格）
    ///   F3 框选清空（以鼠标为中心的 21×13 区域拆掉，不动箱子等容器）
    ///   F4 一键补背景墙（以鼠标为中心的 21×13 区域补石墙）
    ///   F5 自动铺火把（面向方向地面等距放 4 个火把）
    /// </summary>
    [HarmonyPatch]
    public class BuildToolsPatch
    {
        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (!QolUtil.CanUseKeys()) return;
            var p = Main.LocalPlayer;
            if (p == null || p.dead) return;

            if (QolUtil.Pressed(Keys.F1) && Config.Get("BuildPlatform", true))
                BuildPlatform(p);
            if (QolUtil.Pressed(Keys.F2) && Config.Get("Hellevator", true))
                BuildHellevator(p);
            if (QolUtil.Pressed(Keys.F3) && Config.Get("ClearBox", true))
                ClearBox();
            if (QolUtil.Pressed(Keys.F4) && Config.Get("WallFill", true))
                FillWalls();
            if (QolUtil.Pressed(Keys.F5) && Config.Get("TorchPlace", true))
                PlaceTorches(p);
        }

        private static void BuildPlatform(Player p)
        {
            int px = (int)(p.Center.X / 16f);
            int py = (int)((p.position.Y + p.height) / 16f) - 1;
            int dir = p.direction == 0 ? 1 : p.direction;
            bool torch = Config.Get("TorchPlace", true);
            int placed = 0, torches = 0;

            for (int d = 2; d <= 62; d++)
            {
                int x = px + dir * d;
                if (!WorldGen.InWorld(x, py, 1)) break;
                if (QolUtil.PlaceTile(x, py, TileID.Platforms, 0))
                    placed++;
                if (torch && d % 8 == 0)
                {
                    if (QolUtil.PlaceTile(x, py - 1, TileID.Torches, 0))
                        torches++;
                }
            }

            QolUtil.Toast("铺平台 " + placed + " 格" + (torch ? "（火把 " + torches + " 支）" : ""));
            QolUtil.Log("BuildPlatform", "放平台 " + placed + " 格" + (torch ? " + 火把 " + torches : ""));
        }

        private static void BuildHellevator(Player p)
        {
            int cx = (int)(p.Center.X / 16f);
            int cy = (int)(p.Center.Y / 16f) + 2;
            int dug = 0;

            for (int d = 0; d < 120; d++)
            {
                int y = cy + d;
                if (y >= Main.maxTilesY - 20) break;
                for (int w = -1; w <= 0; w++)
                {
                    int x = cx + w;
                    if (!WorldGen.InWorld(x, y, 1)) continue;
                    var t = Main.tile[x, y];
                    if (t == null || !t.active()) continue;
                    if (TileID.Sets.IsAContainer[t.type]) continue;
                    if (QolUtil.KillTileAt(x, y, true)) dug++;
                }
            }

            QolUtil.Toast("地狱直通车：挖掉 " + dug + " 格");
            QolUtil.Log("Hellevator", "挖掉 " + dug + " 格 @x=" + cx);
        }

        private static void ClearBox()
        {
            int mx = (int)(Main.MouseWorld.X / 16f);
            int my = (int)(Main.MouseWorld.Y / 16f);
            int hw = 10, hh = 6, count = 0;

            for (int x = mx - hw; x <= mx + hw; x++)
            {
                for (int y = my - hh; y <= my + hh; y++)
                {
                    if (!WorldGen.InWorld(x, y, 1)) continue;
                    var t = Main.tile[x, y];
                    if (t == null || !t.active()) continue;
                    if (TileID.Sets.IsAContainer[t.type]) continue;
                    if (QolUtil.KillTileAt(x, y, true)) count++;
                }
            }

            QolUtil.Toast("区域清空：" + count + " 格");
            QolUtil.Log("ClearBox", "清空 " + count + " 格 @" + mx + "," + my);
        }

        private static void FillWalls()
        {
            int mx = (int)(Main.MouseWorld.X / 16f);
            int my = (int)(Main.MouseWorld.Y / 16f);
            int hw = 10, hh = 6, count = 0;

            for (int x = mx - hw; x <= mx + hw; x++)
            {
                for (int y = my - hh; y <= my + hh; y++)
                {
                    if (!WorldGen.InWorld(x, y, 1)) continue;
                    var t = Main.tile[x, y];
                    if (t == null || t.wall != 0) continue;
                    if (QolUtil.PlaceWall(x, y, WallID.Stone)) count++;
                }
            }

            QolUtil.Toast("补背景墙：" + count + " 格");
            QolUtil.Log("WallFill", "补墙 " + count + " 格 @" + mx + "," + my);
        }

        private static void PlaceTorches(Player p)
        {
            int px = (int)(p.Center.X / 16f);
            int py = (int)(p.Center.Y / 16f);
            int dir = p.direction == 0 ? 1 : p.direction;
            int placed = 0;

            for (int d = 2; d <= 26; d += 6)
            {
                int x = px + dir * d;
                for (int dy = -8; dy <= 10; dy++)
                {
                    int y = py + dy;
                    if (!WorldGen.InWorld(x, y, 2)) continue;
                    var t = Main.tile[x, y];
                    var b = Main.tile[x, y + 1];
                    if (t == null || b == null) continue;
                    if (!t.active() && b.active() && b.type != TileID.Platforms)
                    {
                        if (QolUtil.PlaceTile(x, y, TileID.Torches, 0))
                            placed++;
                        break;
                    }
                }
            }

            QolUtil.Toast("已放火把 " + placed + " 支");
            QolUtil.Log("TorchPlace", "放火把 " + placed);
        }
    }
}
