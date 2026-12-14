# Steam 启动项自动注入（推荐）

不用后台守护脚本，直接改 Steam 启动项。以后从 Steam 点"开始游戏"，游戏会自动注入补丁。

## 设置（一次，30 秒）

1. Steam 库 → 右键 **Terraria** → **属性**
2. 在"通用"标签下找到 **启动选项**
3. 填入下面这一行（注意把路径改成你自己的实际路径）：

```
"C:\Users\Admin.DESKTOP-GAVOJSE\WorkBuddy\2026-12-14-19-14-41\createwand-1.4.6-final\TerrariaLoader.exe" --steam %command%
```

4. 关闭属性窗口，从 Steam 正常启动 Terraria
5. 游戏启动后等约 10 秒，补丁自动注入；进世界魔杖自动进背包

## 为什么用这个而不是守护脚本

- Steam 启动项在游戏**启动那一刻**就开始注入，比"检测到进程后再等 10 秒"更早，UI 类补丁（魔杖面板、显示类功能）能正确挂上
- 不依赖后台常驻脚本
- Steam 会正确显示"正在游戏"（Loader 会保持运行直到游戏退出）

## 参数说明

- `--steam`：告诉 Loader 用 Steam 模式（启动游戏→注入→保持守护）
- `%command%`：Steam 变量，展开为 Terraria 本体路径，Loader 靠它找到游戏 exe

## 常见问题

**Q：启动项填了没反应？**
- 确认路径用**双引号**包住（路径含空格时必须）
- 确认 `%command%` 没漏
- 桌面看 `TerrariaPatchInjector-ok.txt` 是否生成（生成=注入成功）

**Q：游戏没启动？**
- 看 `TerrariaPatchInjector-error.txt`（注入报错）
- 确认杀毒没拦截 EasyHook
- 若你说"启动器进多人模式魔杖不能用"——请用本方案（Steam 启动项），它不是守护脚本

**Q：要以管理员身份运行吗？**
- 一般不用。若注入报 ACCESS_DENIED，右键 TerrariaLoader.exe → 属性 → 兼容性 → 勾选"以管理员身份运行"

**Q：想恢复原版？**
- 清空 Steam 启动选项即可

## 与守护脚本的关系

`auto-inject/` 目录里的守护脚本是**备用方案**。用了 Steam 启动项后，可以双击 `UNINSTALL.vbs` 卸载守护，两者不必同时开。
