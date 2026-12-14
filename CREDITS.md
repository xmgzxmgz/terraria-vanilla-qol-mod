# 致谢 / Credits

本项目派生自开源项目 **CreateWand Patch**（作者 luruizhe953-netizen，MIT 许可），
原仓库：https://github.com/luruizhe953-netizen/tr-createwand

在此基础上的改动：
- 适配 **Terraria 1.4.6.2**（原项目锁 1.4.5.8）：
  - `Tile` 拷贝构造改为 `Clone()`
  - `Item.TurnToAir()` 无参签名
  - `PlaceThing_PaintScrapper` → `PlaceThing_PaintScraper` 改名
  - `WorldGen.PlaceWall` 返回 void、参数名大小写适配
- 汉化所有界面与功能名
- 新增 5 个体验优化功能（堆叠上限、不掉墓碑、无限弹药、旅行商人刷新、自动存钱）
- 完善中英双语 README 与联机/使用文档

感谢上游作者的开源贡献。

本项目依赖：
- [Harmony](https://github.com/pardeike/Harmony) — 运行时补丁
- [EasyHook](https://github.com/EasyHook/EasyHook) — 进程注入
- [Newtonsoft.Json](https://www.newtonsoft.com/json) — 配置存储

Terraria 版权归 Re-Logic 所有。本项目为非官方爱好者作品。
