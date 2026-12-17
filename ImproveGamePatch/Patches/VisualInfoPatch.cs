using HarmonyLib;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace ImproveGamePatch.Patches
{
    /// <summary>
    /// 纯客户端渲染的联机信息类功能（不改任何游戏数值，联机最安全）：
    ///   TeammateHUD   队友血条 + 方向 + 距离
    ///   BossPointer   Boss 血条 + 方向 + 距离（屏幕顶部）
    ///   NpcHealthBars 附近怪物头顶显示血条
    /// </summary>
    [HarmonyPatch]
    public class VisualInfoPatch
    {
        [HarmonyPatch(typeof(Main), "DrawInterface")]
        [HarmonyPostfix]
        private static void Postfix_DrawInterface()
        {
            if (Main.gameMenu) return;
            var local = Main.LocalPlayer;
            if (local == null || !local.active) return;

            bool mate = Config.Get("TeammateHUD", true);
            bool boss = Config.Get("BossPointer", true);
            bool bars = Config.Get("NpcHealthBars", true);
            if (!mate && !boss && !bars) return;

            var sb = Main.spriteBatch;
            bool begun = false;
            try
            {
                sb.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend);
                begun = true;
                if (bars) DrawNpcBars(sb);
                if (mate) DrawTeammates(sb, local);
                if (boss) DrawBossPointer(sb, local);
            }
            catch { }
            finally
            {
                if (begun) { try { sb.End(); } catch { } }
            }
        }

        private static void Fill(SpriteBatch sb, Texture2D px, float x, float y, float w, float h, Color c)
            => sb.Draw(px, new Rectangle((int)x, (int)y, (int)w, (int)h), c);

        private static void DrawNpcBars(SpriteBatch sb)
        {
            var px = TextureAssets.MagicPixel.Value;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                var n = Main.npc[i];
                if (n == null || !n.active || n.life <= 0 || n.friendly || n.townNPC || n.dontTakeDamage) continue;
                if (n.lifeMax < 20) continue;
                if (n.realLife >= 0 && n.realLife != n.whoAmI) continue;

                Vector2 world = new Vector2(n.position.X + n.width / 2f, n.position.Y - 10f);
                Vector2 sp = Vector2.Transform(world - Main.screenPosition, Main.GameViewMatrix.ZoomMatrix);
                if (sp.X < -60f || sp.X > Main.screenWidth + 60f || sp.Y < 0f || sp.Y > Main.screenHeight + 40f) continue;

                const int W = 46, H = 5;
                int bx = (int)sp.X - W / 2, by = (int)sp.Y - H;
                Fill(sb, px, bx - 1, by - 1, W + 2, H + 2, new Color(0, 0, 0, 190));
                float ratio = (float)n.life / n.lifeMax;
                Color c = ratio > 0.5f ? new Color(90, 220, 90) : (ratio > 0.25f ? new Color(240, 200, 60) : new Color(230, 70, 70));
                Fill(sb, px, bx, by, (int)(W * ratio), H, c);
            }
        }

        private static void DrawTeammates(SpriteBatch sb, Player local)
        {
            var px = TextureAssets.MagicPixel.Value;
            var font = FontAssets.MouseText.Value;
            float x = 12f, y = 64f;
            for (int i = 0; i < Main.maxPlayers; i++)
            {
                var o = Main.player[i];
                if (o == null || !o.active || i == Main.myPlayer) continue;

                Vector2 d = o.Center - local.Center;
                string s = "队友 " + o.name + "  " + (int)o.statLife + "/" + (int)o.statLifeMax2
                           + "  " + (int)(d.Length() / 16f) + "格 " + QolUtil.DirArrow(d)
                           + (o.dead ? " [死亡]" : "");
                ChatManager.DrawColorCodedStringWithShadow(sb, font, s, new Vector2(x, y),
                    new Color(140, 220, 255), 0f, Vector2.Zero, Vector2.One * 0.85f);

                float ratio = o.statLifeMax2 > 0 ? MathHelper.Clamp((float)o.statLife / o.statLifeMax2, 0f, 1f) : 0f;
                Fill(sb, px, x, y + 22, 180, 8, new Color(0, 0, 0, 180));
                Fill(sb, px, x + 1, y + 23, (int)(178 * ratio), 6, new Color(80, 200, 110));
                y += 38f;
            }
        }

        private static void DrawBossPointer(SpriteBatch sb, Player local)
        {
            var font = FontAssets.MouseText.Value;
            NPC boss = null;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                var n = Main.npc[i];
                if (n != null && n.active && n.boss && n.life > 0) { boss = n; break; }
            }
            if (boss == null) return;

            Vector2 d = boss.Center - local.Center;
            string name = "Boss";
            try { name = string.IsNullOrEmpty(boss.TypeName) ? "Boss" : boss.TypeName; } catch { }
            string s = name + "  " + boss.life + "/" + boss.lifeMax + "  " + (int)(d.Length() / 16f) + "格 " + QolUtil.DirArrow(d);
            float w = ChatManager.GetStringSize(font, s, Vector2.One).X;
            float x = (Main.screenWidth - w) / 2f, y = 64f;
            ChatManager.DrawColorCodedStringWithShadow(sb, font, s, new Vector2(x, y),
                new Color(255, 130, 130), 0f, Vector2.Zero, Vector2.One);
        }
    }
}
