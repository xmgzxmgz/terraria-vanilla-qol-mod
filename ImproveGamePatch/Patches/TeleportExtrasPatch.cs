using System.Collections.Generic;
using HarmonyLib;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework.Input;
using Terraria;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 传送三件套（全部走原版位置同步，联机可用）：
    ///   G   : 循环传送到队友身边
    ///   V   : 传送回上次死亡点
    ///   F6  : 保存当前坐标为航点；J 键：传送回航点
    /// </summary>
    [HarmonyPatch]
    public class TeleportExtrasPatch
    {
        private static bool _hasDeath;
        private static float _deathX, _deathY;
        private static bool _hasWaypoint;
        private static float _wpX, _wpY;
        private static int _teammateIndex;

        [HarmonyPatch(typeof(Player), nameof(Player.KillMe))]
        [HarmonyPrefix]
        private static void Prefix_KillMe(Player __instance)
        {
            try
            {
                if (Main.netMode == 2) return;
                if (__instance == null || __instance.whoAmI != Main.myPlayer) return;
                _deathX = __instance.Center.X / 16f;
                _deathY = __instance.Center.Y / 16f;
                _hasDeath = true;
                TriggerLog.Write("DeathTeleport", "记录死亡点 " + (int)_deathX + "," + (int)_deathY);
            }
            catch { }
        }

        [HarmonyPatch(typeof(Main), "Update")]
        [HarmonyPostfix]
        private static void Postfix_Update()
        {
            if (!QolUtil.CanUseKeys()) return;
            var p = Main.LocalPlayer;
            if (p == null || p.dead) return;

            // 队友传送
            if (QolUtil.Pressed(Keys.G) && Config.Get("TeammateTeleport", true))
            {
                var mates = new List<Player>();
                for (int i = 0; i < Main.maxPlayers; i++)
                {
                    var o = Main.player[i];
                    if (o != null && o.active && i != Main.myPlayer && !o.dead)
                        mates.Add(o);
                }
                if (mates.Count == 0)
                {
                    QolUtil.Toast("没有可传送的队友（仅联机时可用）");
                }
                else
                {
                    if (_teammateIndex < 0 || _teammateIndex >= mates.Count) _teammateIndex = 0;
                    var t = mates[_teammateIndex % mates.Count];
                    _teammateIndex = (_teammateIndex + 1) % mates.Count;
                    QolUtil.TeleportToTile(t.Center.X / 16f, t.Center.Y / 16f);
                    QolUtil.Toast("已传送到队友 " + t.name);
                    QolUtil.Log("TeammateTeleport", "-> " + t.name + " @" + (int)(t.Center.X / 16f) + "," + (int)(t.Center.Y / 16f));
                }
            }

            // 死亡点传送
            if (QolUtil.Pressed(Keys.V) && Config.Get("DeathTeleport", true))
            {
                if (_hasDeath)
                {
                    QolUtil.TeleportToTile(_deathX, _deathY);
                    QolUtil.Toast("已传送回死亡点 (" + (int)_deathX + ", " + (int)_deathY + ")");
                    QolUtil.Log("DeathTeleport", "传到死亡点");
                }
                else
                {
                    QolUtil.Toast("还没有记录到死亡点（死一次后会自动记录）");
                }
            }

            // 航点
            if (Config.Get("WaypointTeleport", true))
            {
                if (QolUtil.Pressed(Keys.F6))
                {
                    _wpX = p.Center.X / 16f;
                    _wpY = p.Center.Y / 16f;
                    _hasWaypoint = true;
                    QolUtil.Toast("航点已保存 (" + (int)_wpX + ", " + (int)_wpY + ")  按 J 传送回这里");
                    QolUtil.Log("WaypointTeleport", "保存航点 " + (int)_wpX + "," + (int)_wpY);
                }
                if (QolUtil.Pressed(Keys.J))
                {
                    if (_hasWaypoint)
                    {
                        QolUtil.TeleportToTile(_wpX, _wpY);
                        QolUtil.Toast("已传送回航点 (" + (int)_wpX + ", " + (int)_wpY + ")");
                        QolUtil.Log("WaypointTeleport", "传回航点");
                    }
                    else
                    {
                        QolUtil.Toast("还没保存航点：先按 F6 保存当前位置");
                    }
                }
            }
        }
    }
}
