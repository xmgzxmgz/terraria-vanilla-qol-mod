' 立即启动守护（不安装开机自启）——用于测试
Option Explicit
Dim shell, baseDir, target
Set shell = CreateObject("WScript.Shell")
baseDir = Left(WScript.ScriptFullName, InStrRev(WScript.ScriptFullName, "\"))
target = baseDir & "watcher.vbs"
shell.Run "wscript.exe """ & target & """", 0, False
MsgBox "守护已启动。现在启动 Terraria 会自动注入。日志：" & baseDir & "auto-inject.log", 64, "完成"
