# Terraria 原版 QoL 补丁集

[![License: MIT](https://img.shields.io/badge/许可证-MIT-yellow.svg)](LICENSE)
[![Terraria](https://img.shields.io/badge/Terraria-1.4.6.2-green.svg)](https://terraria.org)
[![平台](https://img.shields.io/badge/平台-Windows-blue.svg)](https://www.microsoft.com/windows)

**在「原版」泰拉瑞亚上用创造魔杖和一堆实用功能——不需要 tModLoader，不替换游戏文件。**

[简体中文](README.zh-CN.md) · [English](README.md)

---

## 这是什么？

这是一个针对 **原版泰拉瑞亚 1.4.6.2** 的**运行时注入补丁集**。它用 [Harmony](https://github.com/pardeike/Harmony) 在运行中的游戏进程里打补丁，给**原始、未修改的游戏**加上创造魔杖（蓝图/批量建造）和一系列 QoL（体验优化）功能。

和 **tModLoader** 不同：你**不用装另一个客户端、不用替换 `Terraria.exe`、原版存档照用**。启动原版游戏 → 运行注入器 → 补丁只在内存里生效，关掉游戏一切恢复原版。

> **关键词**：泰拉瑞亚原版模组、泰拉瑞亚 QoL、泰拉瑞亚插件、不用 tModLoader、泰拉瑞亚注入、Harmony 补丁、泰拉瑞亚 1.4.6 模组、创造魔杖、建筑魔杖、原版联机模组、泰拉瑞亚工具。

## 功能

### 创造魔杖（CreateWandPatch）
- **蓝图放置**：PNG 色图或精确 `.cwmap` / `qotstruct` 数据（物块/墙/样式 1:1）
- 内置预设、可调逐格速度、重复放置（防回档）、材料消耗开关
- 区域清空、框选导出 PNG、支持电路与油漆
- **联机感知**：通过原版网络消息（`msg17 TileManipulation`）放置，服务端可见

### 体验优化（ImproveGamePatch）
游戏内面板（**`~`** 键）逐项开关：

| 功能 | 说明 |
|---|---|
| 连锁挖矿 | BFS 连锁开采相连矿脉 |
| 旗帜增益 | 背包里的旗帜提供增益 |
| 快速提炼 | 瞬间处理淤泥/雪泥 |
| 便携制作 | 背包内制作站与增益生效 |
| 无限增益 | 携带 1 瓶药水 = 永久增益 |
| 回家传送 | **`H`** 一键回家 |
| 堆叠上限 9999 | 物品堆叠上限提升到 9999 |
| 死亡不掉墓碑 | 死亡不掉落墓碑（金币照掉） |
| 无限弹药 | 远程武器不消耗弹药 |
| 旅行商人刷新 | **`T`** 立即刷新商店库存（单机） |
| 自动存钱 | 金币自动存入猪猪罐 |
| **自动钓鱼** | 手持鱼竿+鱼饵自动抛竿/咬钩收竿 |
| **自动喝药** | 血量低于45%自动喝治疗药水 |
| **自动续增益** | 自动用增益药水续 Buff |
| **自动开袋** | 自动打开 Boss 袋 / 鱼匣 / 礼物袋等 |
| **扩大拾取范围** | 拾取范围约 +26 格 |
| **自动清理垃圾** | 凝胶/泥土等堆到 500 自动丢出 |
| **连锁砍树** | 砍一格整棵树一起倒 |
| **地图点击传送** | 全屏地图左键点击任意位置传送（联机可用） |
| **坐标传送** | 聊天框输入 `/tp X Y` 传送 |
| **队友传送** | **`G`** 循环传送到队友身边 |
| **死亡点传送** | **`V`** 传回上次死亡点 |
| **航点传送** | **`F6`** 存航点，**`J`** 传回航点 |
| **一键铺平台** | **`F1`** 朝面向方向铺 60 格平台（自动插火把） |
| **地狱直通车** | **`F2`** 脚下垂直挖 2×120 直通地下 |
| **区域清空** | **`F3`** 以鼠标为中心 21×13 区域清掉 |
| **一键补背景墙** | **`F4`** 以鼠标为中心 21×13 补石墙 |
| **自动铺火把** | **`F5`** 朝面向方向地面放火把 |
| **队友血条方向** | 屏幕左侧显示队友血量/方向/距离 |
| **Boss 方向指针** | 屏幕顶部显示 Boss 血量/方向/距离 |
| **怪物血条** | 附近怪物头顶显示血条 |

所有面板与功能名均为**简体中文**。传送与建造类全部走原版网络消息（`msg13`/`msg17`），**原版服务端和 Steam 联机下都能生效**；视觉类为纯客户端渲染。

## 安装与使用

### 要求
- **正版泰拉瑞亚 1.4.6.2**（Steam / GOG）。本项目**不分发游戏文件**。
- Windows 10/11。

### 推荐：Steam 启动项自动注入（时机最早，最可靠）
在 Steam 里给 Terraria 设置启动选项（右键游戏 → 属性 → 启动选项）：

```
"<TerrariaLoader.exe 所在路径>" --steam %command%
```

以后从 Steam 点"开始游戏"就会**在游戏启动时立刻注入**，魔杖面板等 UI 功能能正确挂上。详见 [Steam启动项设置.md](Steam启动项设置.md)。

> 备用：`auto-inject/INSTALL.vbs` 是守护脚本方案（检测到游戏后注入，时机较晚）。两种选一种即可，不要同时开。

### 手动步骤
1. 启动 Terraria 1.4.6.2
2. **管理员身份**运行 `TerrariaLoader.exe`（杀毒拦截 EasyHook 请放行）；桌面出现 `TerrariaPatchInjector-ok.txt` 即成功
3. 进世界约 1 秒后，创造魔杖会**自动加入背包**（无需按键）；若丢失可按 **`P`** 补发。手持魔杖后：
   - **右键** — 魔杖设置面板（蓝图/预设）
   - **左键** — 放置
4. 按 **`~`** 打开 QoL 面板开关功能

> **重要：注入时机**。补丁必须在**进入世界之前**注入（启动游戏 → 运行注入器 → 再进世界/加入服务器）。
> 如果先进了世界再注入，部分被动功能可能要到下次 Update 才生效。每次重启游戏都要重新注入一次。

完整热键见 [USAGE.md](USAGE.md)，联机见 [MULTIPLAYER.md](MULTIPLAYER.md)。

## 联机（Steam 开服并开始游戏 / 独立服务器）

- 支持**原版**服务端。**TShock 6.2.1 只支持 1.4.5.8**，1.4.6 请用原版服务端或 Steam「开服并开始游戏」。
- **Host & Play**：房主注入补丁，朋友用原版客户端加入即可看到你建的东西；**朋友想用魔杖必须自己也注入同一份补丁**（魔杖是本补丁注册的自定义物品 6196，原版没有）。
- 独立服务器：每个想用魔杖的玩家本地注入，图格通过标准网络消息同步。

详见 [MULTIPLAYER.md](MULTIPLAYER.md)。

## 从源码构建

```powershell
# 需要 .NET SDK 8+ 和本地 Terraria 1.4.6.2
# CreateWandPatch/Directory.Build.props 里把 TerrariaSteam 指向你的泰拉目录
dotnet build CreateWandPatch/CreateWandPatch.csproj -c Release
dotnet build ImproveGamePatch/ImproveGamePatch.csproj -c Release
dotnet build TerrariaPatchLoader/TerrariaLoader/TerrariaLoader.csproj -c Release
```

构建引用你自己安装目录里的 `Terraria.exe` / `ReLogic.dll`。游戏二进制和反编译代码**永不提交**。

## 诊断

日志写在桌面：
- `QoL-trigger.log` — **每个功能实际触发时记一行**，用来确认功能是否真的在工作（被动功能首次生效还会在游戏内弹出 `[改善体验] xxx 已生效` 提示）
- `CreateWandPatch-harmony.txt` / `ImproveGamePatch-harmony.txt` — 每个补丁的加载状态（找 `FAIL`）
- `CreateWandPatch-mp.log` — 联机回档检测
- `CreateWandPatch-outgoing-net.log` / `incoming-net.log` — 网络包（**`F9`** 开关）

> 注意：多数 QoL 是被动生效的（堆叠、旗帜增益、无限增益、自动存钱等），不会有持续提示；
> 连锁挖矿需实际挖矿、无限弹药需射击、不掉墓碑需死亡才触发。看 `QoL-trigger.log` 即可确认。

## 免责声明

本项目由 AI 辅助（vibe coding）迭代开发，**未经专业审计**。注入与内存修改有风险：可能崩溃、坏档、联机被踢。**使用前请备份角色和世界**，风险自负。

Terraria 版权归 Re-Logic 所有。本项目为非官方爱好者作品，与 Re-Logic 无关联、未获其认可。

## 致谢

派生自 [CreateWand Patch](https://github.com/luruizhe953-netizen/tr-createwand)（MIT），在 1.4.6.2 适配、汉化与新增功能基础上发展。见 [CREDITS.md](CREDITS.md)。

## 许可证

MIT — 见 [LICENSE](LICENSE)。
