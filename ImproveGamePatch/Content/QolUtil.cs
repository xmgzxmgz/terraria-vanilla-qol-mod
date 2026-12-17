using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.ID;

namespace ImproveGamePatch.Content
{
    /// <summary>
    /// 联机可用的通用工具：传送、放/拆方块、按键边沿检测、提示与日志。
    /// 所有操作都走原版网络消息（msg13 位置同步 / msg17 方块操作），
    /// 因此原版服务端（含 Steam Host &amp; Play、独立服）都会接受。
    /// </summary>
    public static class QolUtil
    {
        private static readonly Dictionary<Keys, bool> _prev = new Dictionary<Keys, bool>();

        /// <summary>按键按下沿（每帧只触发一次）。</summary>
        public static bool Pressed(Keys k)
        {
            bool down = Keyboard.GetState().IsKeyDown(k);
            bool was;
            if (!_prev.TryGetValue(k, out was)) was = false;
            _prev[k] = down;
            return down && !was;
        }

        public static bool CanUseKeys()
        {
            return !Main.gameMenu && !Main.drawingPlayerChat && !Main.editSign && !Main.editChest
                   && !Main.inFancyUI && !Main.ingameOptionsWindow
                   && Main.LocalPlayer != null && Main.LocalPlayer.active;
        }

        public static void Toast(string text)
        {
            try { Main.NewText("[改善体验] " + text, 120, 220, 160); } catch { }
        }

        public static void Log(string feature, string detail)
        {
            TriggerLog.Write(feature, detail);
        }

        /// <summary>传送到图格坐标（tx,ty），自动找上方空位。</summary>
        public static void TeleportToTile(float tx, float ty)
        {
            var p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead) return;

            tx = MathHelper.Clamp(tx, 10f, Main.maxTilesX - 10f);
            ty = MathHelper.Clamp(ty, 10f, Main.maxTilesY - 20f);

            int ix = (int)tx, iy = (int)ty;
            for (int i = 0; i < 24 && iy > 10; i++)
            {
                var t = Main.tile[ix, iy];
                if (t == null || !t.active()) break;
                iy--;
            }
            Vector2 center = new Vector2(tx * 16f + 8f, iy * 16f + 8f);
            TeleportToWorld(center - new Vector2(p.width / 2f, p.height / 2f));
        }

        /// <summary>设置本地玩家坐标并立即用 msg13 同步给服务端（原版服务端不校验距离）。</summary>
        public static void TeleportToWorld(Vector2 pos)
        {
            var p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead) return;
            try
            {
                p.Teleport(pos, 0);
                if (Main.netMode == 1)
                    NetMessage.SendData(13, -1, Main.myPlayer, null, Main.myPlayer);
            }
            catch { }
        }

        /// <summary>放置图格：本地放置 + 联机时发 msg17(1)。</summary>
        public static bool PlaceTile(int x, int y, ushort tileType, int style = 0)
        {
            if (!WorldGen.InWorld(x, y, 1)) return false;
            var tile = Main.tile[x, y];
            if (tile == null) { tile = new Tile(); Main.tile[x, y] = tile; }
            if (tile.active()) return false;

            bool ok = WorldGen.PlaceTile(x, y, tileType, mute: true, forced: true, plr: -1, style: style);
            if (ok && Main.netMode == 1)
                NetMessage.SendData(17, -1, -1, null, 1, x, y, tileType, style);
            return ok;
        }

        /// <summary>破坏图格：联机时发 msg17(0)，本地也立即处理。</summary>
        public static bool KillTileAt(int x, int y, bool noItem = false)
        {
            if (!WorldGen.InWorld(x, y, 1)) return false;
            var tile = Main.tile[x, y];
            if (tile == null || (!tile.active() && tile.wall == 0)) return false;
            if (Main.netMode == 1)
                NetMessage.SendData(17, -1, -1, null, 0, x, y);
            WorldGen.KillTile(x, y, false, false, noItem);
            return true;
        }

        /// <summary>放置背景墙：联机时发 msg17(3)。</summary>
        public static bool PlaceWall(int x, int y, ushort wallType)
        {
            if (!WorldGen.InWorld(x, y, 1)) return false;
            var tile = Main.tile[x, y];
            if (tile == null) { tile = new Tile(); Main.tile[x, y] = tile; }
            if (tile.wall != 0) return false;

            WorldGen.PlaceWall(x, y, wallType);
            bool ok = Main.tile[x, y].wall == wallType;
            if (ok && Main.netMode == 1)
                NetMessage.SendData(17, -1, -1, null, 3, x, y, wallType);
            return ok;
        }

        /// <summary>玩家朝向的“前方”（水平+垂直方向）单位向量，用于八方向箭头显示。</summary>
        public static string DirArrow(Vector2 delta)
        {
            if (delta.LengthSquared() < 1f) return "·";
            float ax = Math.Abs(delta.X), ay = Math.Abs(delta.Y);
            if (ax > ay * 2f) return delta.X > 0 ? "→" : "←";
            if (ay > ax * 2f) return delta.Y > 0 ? "↓" : "↑";
            if (delta.X > 0) return delta.Y > 0 ? "↘" : "↗";
            return delta.Y > 0 ? "↙" : "↖";
        }
    }
}
