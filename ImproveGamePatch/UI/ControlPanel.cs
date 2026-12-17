using System;
using ImproveGamePatch.Content;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Terraria;
using Terraria.GameContent;
using Terraria.UI.Chat;

namespace ImproveGamePatch.UI
{
    public static class ControlPanel
    {
        private static bool _open, _wasKeyDown;
        private static Keys _hotkey = Keys.OemTilde;
        private static Vector2 _pos = new Vector2(450, 140);
        private static Vector2 _size = new Vector2(1000, 760);
        private static bool _dragging;
        private static Vector2 _dragOff;
        private const float RowH = 42f, TitleH = 52f;
        private const float Fn = 1.05f, Fd = 0.72f, Ft = 1.25f;
        private const float TogW = 44f, TogH = 24f;
        private const float Margin = 20f, Gap = 20f;

        private static readonly (string key, string name, string desc)[] Feat =
        {
            ("VeinMiner","连锁挖矿","挖矿时整条矿脉一起掉"),
            ("TreeChop","连锁砍树","砍树时整棵树一起倒"),
            ("BannerPatch","旗帜增益","背包里的旗帜提供增益"),
            ("FasterExtractinator","快速提炼","瞬间处理淤泥/雪泥"),
            ("PortableStation","便携制作","背包内制作站与增益生效"),
            ("InfiniteBuff","无限增益","携带 1 瓶药水 = 永久增益"),
            ("HomeTeleport","回家传送","[H] 用背包传送物品回家"),
            ("MaxStack","堆叠上限 9999","所有可堆叠物品上限 9999"),
            ("NoTombstone","死亡不掉墓碑","死亡不掉墓碑（金币照掉）"),
            ("InfiniteAmmo","无限弹药","远程武器不消耗弹药"),
            ("RefreshTravelShop","旅行商人刷新","[T] 单机刷新旅行商人库存"),
            ("AutoPiggyBank","自动存钱","金币自动存入猪猪罐"),
            ("AutoFishing","自动钓鱼","手持鱼竿自动抛竿/收竿"),
            ("AutoHeal","自动喝药","血量低于45%自动喝治疗药水"),
            ("AutoBuff","自动续增益","自动用增益药水续Buff"),
            ("AutoOpenBag","自动开袋","自动开Boss袋/鱼匣/礼袋等"),
            ("PickupRange","扩大拾取范围","拾取范围约 +26 格"),
            ("AutoTrash","自动清理垃圾","凝胶/泥土等堆到500自动丢出"),
            ("MapTeleport","地图点击传送","全屏地图左键点击即传送"),
            ("CoordTeleport","坐标传送","聊天输 /tp X Y 传送"),
            ("TeammateTeleport","队友传送","[G] 循环传到队友身边"),
            ("DeathTeleport","死亡点传送","[V] 传回上次死亡点"),
            ("WaypointTeleport","航点传送","[F6]存点  [J]传回"),
            ("BuildPlatform","一键铺平台","[F1] 朝向铺60格平台"),
            ("Hellevator","地狱直通车","[F2] 脚下挖2×120直通地下"),
            ("ClearBox","区域清空","[F3] 鼠标处21×13清空"),
            ("WallFill","一键补背景墙","[F4] 鼠标处21×13补石墙"),
            ("TorchPlace","自动铺火把","[F5] 朝向放火把（铺平台时也插）"),
            ("TeammateHUD","队友血条方向","屏幕左侧显示队友血量/方向"),
            ("BossPointer","Boss 方向指针","屏幕顶部显示Boss血量/方向"),
            ("NpcHealthBars","怪物血条","附近怪物头顶显示血条"),
        };

        private static int _fc;
        private static Rectangle[] _togRects;
        private static KeyboardState _sharedKb;
        private static int _kbFrame;

        static ControlPanel()
        {
            _fc = Feat.Length;
            _togRects = new Rectangle[_fc];
        }

        public static KeyboardState Kb
        {
            get { _kbFrame++; if (_kbFrame % 12 == 0) _sharedKb = Keyboard.GetState(); return _sharedKb; }
        }

        private static int RowsPerCol => (_fc + 1) / 2;
        private static float ColW => (_size.X - Margin * 2f - Gap) / 2f;

        public static void Update()
        {
            var ks = Kb;
            bool k = ks.IsKeyDown(_hotkey) && !Main.drawingPlayerChat;
            if (k && !_wasKeyDown) _open = !_open;
            _wasKeyDown = k;
            if (!_open) return;

            int mx = Main.mouseX, my = Main.mouseY;
            var panR = new Rectangle((int)_pos.X, (int)_pos.Y, (int)_size.X, (int)_size.Y);
            if (panR.Contains(mx, my)) Main.LocalPlayer.mouseInterface = true;

            var tR = new Rectangle((int)_pos.X, (int)_pos.Y, (int)_size.X, (int)TitleH);
            if (_dragging) { if (Main.mouseLeft) _pos = new Vector2(mx, my) - _dragOff; else _dragging = false; return; }
            if (tR.Contains(mx, my) && Main.mouseLeft && Main.mouseLeftRelease) { Main.mouseLeftRelease = false; _dragging = true; _dragOff = new Vector2(mx, my) - _pos; return; }
            int cX = (int)(_pos.X + _size.X - 40), cY = (int)_pos.Y + 6;
            if (new Rectangle(cX, cY, 32, 32).Contains(mx, my) && Main.mouseLeft && Main.mouseLeftRelease) { Main.mouseLeftRelease = false; _open = false; return; }
            if (!panR.Contains(mx, my)) return;

            for (int i = 0; i < _fc; i++)
            {
                if (!_togRects[i].Contains(mx, my)) continue;
                if (Main.mouseLeft && Main.mouseLeftRelease)
                {
                    Main.mouseLeftRelease = false;
                    var (key, _, _) = Feat[i];
                    if (mx - _togRects[i].X < 56) Config.SetAndSave(key, !Config.Get(key, true));
                }
                break;
            }
        }

        public static void Draw(SpriteBatch sb)
        {
            if (!_open) return;
            var px = TextureAssets.MagicPixel.Value;
            var f = FontAssets.MouseText.Value;

            Fill(sb, px, _pos.X + 2, _pos.Y + 2, _size.X - 4, _size.Y - 4, new Color(14, 14, 38, 220));
            Border(sb, px, _pos.X, _pos.Y, _size.X, _size.Y, new Color(120, 120, 190, 255));
            Border(sb, px, _pos.X + 2, _pos.Y + 2, _size.X - 4, _size.Y - 4, new Color(60, 60, 100, 180));

            Fill(sb, px, _pos.X + 2, _pos.Y + 2, _size.X - 4, TitleH - 4, new Color(40, 40, 90, 250));
            Chat(sb, f, "改善体验面板  （~ 开关 / 拖动标题栏移动）  共 " + _fc + " 项", _pos.X + 18, _pos.Y + 11, Color.White, Ft);
            int cX = (int)(_pos.X + _size.X - 40), cY = (int)_pos.Y + 8;
            Chat(sb, f, "X", cX + 11, cY + 4, Color.White, 1.1f);

            int rows = RowsPerCol;
            float colW = ColW;
            for (int i = 0; i < _fc; i++)
            {
                int col = i / rows;
                int row = i % rows;
                float lx = _pos.X + Margin + col * (colW + Gap);
                float curY = _pos.Y + TitleH + 8 + row * RowH;

                var (key, name, desc) = Feat[i];
                bool on = Config.Get(key, true);
                _togRects[i] = new Rectangle((int)lx, (int)curY, (int)colW, (int)RowH);
                bool hov = _togRects[i].Contains(Main.mouseX, Main.mouseY);
                if (hov) Fill(sb, px, _togRects[i], new Color(50, 50, 80, 90));

                float tx = lx + 2, ty = curY + 8;
                Color bgOn = hov ? new Color(70, 210, 90, 250) : new Color(50, 170, 65, 225);
                Color bgOff = hov ? new Color(110, 65, 65, 230) : new Color(80, 48, 48, 210);
                Fill(sb, px, tx + 1, ty + 1, TogW - 2, TogH - 2, on ? bgOn : bgOff);
                float bx = on ? tx + TogW - 14 : tx + 4;
                Fill(sb, px, bx, ty + 4, 10, TogH - 8, Color.White);

                float nx = lx + 52;
                Chat(sb, f, name, nx, curY + 1, hov ? new Color(220, 230, 255) : (on ? Color.White : Color.Gray * 0.4f), Fn);
                Chat(sb, f, desc, nx, curY + 20, (on ? Color.White : Color.Gray * 0.35f) * 0.6f, Fd);
            }
        }

        static void Fill(SpriteBatch sb, Texture2D px, float x, float y, float w, float h, Color c) => sb.Draw(px, new Rectangle((int)x, (int)y, (int)w, (int)h), c);
        static void Fill(SpriteBatch sb, Texture2D px, Rectangle r, Color c) => sb.Draw(px, r, c);
        static void Border(SpriteBatch sb, Texture2D px, float x, float y, float w, float h, Color c) { sb.Draw(px, new Rectangle((int)x, (int)y, (int)w, 1), c); sb.Draw(px, new Rectangle((int)x, (int)(y + h - 1), (int)w, 1), c); sb.Draw(px, new Rectangle((int)x, (int)y, 1, (int)h), c); sb.Draw(px, new Rectangle((int)(x + w - 1), (int)y, 1, (int)h), c); }
        static void Chat(SpriteBatch sb, ReLogic.Graphics.DynamicSpriteFont f, string t, float x, float y, Color c, float sc) => ChatManager.DrawColorCodedStringWithShadow(sb, f, t, new Vector2(x, y), c, 0f, Vector2.Zero, Vector2.One * sc);
        public static bool IsOpen => _open;
    }
}
