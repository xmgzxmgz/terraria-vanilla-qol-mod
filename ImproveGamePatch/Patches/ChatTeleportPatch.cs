using System;
using HarmonyLib;
using ImproveGamePatch.Content;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 坐标传送：在聊天框输入 /tp X Y 回车，直接传送到指定图格坐标（单机/联机通用）。
    /// 在聊天处理前拦截，清空 chatText 避免把命令当聊天发出去。
    /// </summary>
    [HarmonyPatch]
    public class ChatTeleportPatch
    {
        [HarmonyPatch(typeof(Main), "DoUpdate_HandleChat")]
        [HarmonyPrefix]
        private static void Prefix_HandleChat()
        {
            if (!Config.Get("CoordTeleport", true)) return;
            if (!Main.drawingPlayerChat) return;

            string txt = Main.chatText;
            if (string.IsNullOrEmpty(txt)) return;
            txt = txt.Trim();
            if (!txt.StartsWith("/tp", StringComparison.OrdinalIgnoreCase)) return;

            // 只在回车时处理（Enter 键按住也只处理一次，因为随后 chatText 会被清空）
            if (!(Main.inputTextEnter || Main.keyState.IsKeyDown(Microsoft.Xna.Framework.Input.Keys.Enter)))
                return;

            string[] parts = txt.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 3 && int.TryParse(parts[1], out int x) && int.TryParse(parts[2], out int y))
            {
                QolUtil.TeleportToTile(x, y);
                QolUtil.Toast("已传送到 (" + x + ", " + y + ")");
                QolUtil.Log("CoordTeleport", "/tp " + x + " " + y);
            }
            else
            {
                QolUtil.Toast("用法：/tp X Y（例：/tp 1200 350）");
            }

            Main.chatText = "";
        }
    }
}
