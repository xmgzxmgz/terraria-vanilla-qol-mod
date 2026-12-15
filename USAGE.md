# 使用说明 / Usage

## 启动
1. 启动正版 Terraria 1.4.6.2
2. 管理员运行 `TerrariaLoader.exe`（放行杀毒的 EasyHook 提示）
3. 桌面出现 `TerrariaPatchInjector-ok.txt` = 注入成功
4. 确认补丁全挂：桌面 `CreateWandPatch-harmony.txt`、`ImproveGamePatch-harmony.txt` 全部 `OK`、无 `FAIL`

## 创造魔杖热键

| 按键 | 作用 |
|---|---|
| **P** | 领取创造魔杖（物品 6196；进世界约 1 秒后也会自动给一把） |
| 手持 + **右键** | 打开魔杖设置面板（蓝图/预设/清空/速度） |
| 手持 + **左键** | 按当前蓝图/预设放置 |
| **-** / **+** | 上一张 / 下一张蓝图 |
| **\\** | 放置功能总开关（关=仅预览） |
| **[** | 放置前清空模式：关 / 逐格 / 一键 |
| **;** | 精确蓝图放置（图格 1:1） |
| **<** / **>** | 逐格速度（格间帧 0–30，联机调慢更稳） |
| **O** | 重复放置 1→2→3→5→10（防回档） |
| **C** | 材料消耗开关 |
| **B** | 框选区域导出 PNG 蓝图（左键点两个角） |
| **K** | 一键全清（需先切到「只删除」模式） |
| **N** | 联机发包模式面板（单机也能打开查看） |

蓝图文件目录：`文档\My Games\Terraria\CreateWand\*.png`，支持 `*.cwmap` / `*.qotstruct`。

## 体验优化面板（~ 键）
按 **`~`** 打开，点击开关逐项启用/禁用，配置保存在 `文档\My Games\Terraria\ImproveGamePatch\config.json`。

- **H** — 回家传送（需开启对应功能）
- **T** — 旅行商人库存刷新（单机）
- 堆叠上限、无限弹药、不掉墓碑、自动存钱等为持续生效型

## Useful English hotkeys
- `P` get wand · hold wand + `Right click` settings · `Left click` place
- `~` QoL panel · `N` multiplayer send-mode panel
- `-`/`+` blueprints · `<`/`>` speed · `O` repeat · `C` consume · `B` export · `K` clear

## Blueprints
Drop PNG color maps into `Documents\My Games\Terraria\CreateWand\`. Precise formats `.cwmap` / `qotstruct` are supported for 1:1 placement.
