using HarmonyLib;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 地图点击传送：打开全屏地图（M）后，左键点击任意位置直接传送过去。
    /// 走 Player.Teleport + msg13 位置同步，原版服务端直接接受。
    /// </summary>
    [HarmonyPatch]
    public class MapTeleportPatch
    {
        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (!Config.Get("MapTeleport", true)) return;
            if (!Main.mapFullscreen) return;
            if (Main.gameMenu || Main.drawingPlayerChat || Main.editSign || Main.editChest) return;
            if (!(Main.mouseLeft && Main.mouseLeftRelease)) return;

            var p = Main.LocalPlayer;
            if (p == null || !p.active || p.dead) return;

            float scale = Main.mapFullscreenScale;
            if (scale <= 0.01f) return;

            Vector2 m = new Vector2(Main.mouseX, Main.mouseY);
            Vector2 center = new Vector2(Main.screenWidth / 2f, Main.screenHeight / 2f);
            Vector2 tile = Main.mapFullscreenPos + (m - center) / scale;

            if (tile.X < 10f || tile.Y < 10f || tile.X > Main.maxTilesX - 10f || tile.Y > Main.maxTilesY - 20f)
                return;

            QolUtil.TeleportToTile(tile.X, tile.Y);
            QolUtil.Toast("已传送到 (" + (int)tile.X + ", " + (int)tile.Y + ")");
            QolUtil.Log("MapTeleport", "地图点击 -> " + (int)tile.X + "," + (int)tile.Y);
        }
    }
}
