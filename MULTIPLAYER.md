# 联机说明 / Multiplayer

## 服务端选择（重要）
- **TShock 6.2.1 只支持 Terraria 1.4.5.8**，尚无 1.4.6 版本。1.4.6.2 玩家连不上 TShock。
- 因此 1.4.6.2 请用：
  - **Steam「开服并开始游戏」(Host & Play)** —— 最省事，推荐；或
  - **Vanilla 1.4.6.2 独立服务端** (`TerrariaServer.exe`)

## 方案 A：Steam Host & Play（推荐）
Steam 的 Host & Play 中，**房主的游戏进程同时是客户端 + 服务端**。

1. 房主：启动游戏 → 注入补丁 → 多人游戏 → 开服并开始游戏 → 选「仅限好友」或「仅限邀请」
2. 房主进世界按 `P` 拿杖开始建造
3. 朋友：Steam 好友列表对房主「加入游戏」（原版客户端，什么都不用装）
4. 朋友能看到房主建的一切；朋友只有想用魔杖时才需各自注入补丁

优点：房主放置直接写本机世界，无网络延迟、基本不回档。

## 方案 B：独立服务端
1. 用 Vanilla 1.4.6.2 的 `TerrariaServer.exe` 开服
2. 每个想用魔杖的玩家：启动游戏 → 注入补丁 → 连服
3. 图格通过标准网络消息（`msg17 TileManipulation`）同步

联机放置按 **N** 打开发包面板，三种模式：
- **手持·失败同逐格**（默认，推荐）
- **仅本地**（只改自己屏幕，别人看不到，用来试蓝图）
- **只删除**（拆格清场）

## 诊断（出问题看桌面日志）
- `CreateWandPatch-mp.log` 出现 `TileRollback` = 被服务端回档
- `CreateWandPatch-outgoing-net.log` 有没有 `msg17` = 包发出去没
- `F9` 开关网络日志 · `Shift+F9` 只筛图格 · `Ctrl+F9` 闪回检测
- 朋友看不到你建的东西：让朋友小退重进触发区块同步

## English
Use a **Vanilla 1.4.6.2 server** or Steam **Host & Play** — TShock does not support 1.4.6 yet. In Host & Play, the host injects the patch and friends join with a stock client. For dedicated servers, each player who wants the wand injects locally; tiles sync via standard `msg17` packets.
