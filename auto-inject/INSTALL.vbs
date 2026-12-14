' 安装开机自动注入：在启动文件夹创建 watcher.vbs 的快捷方式
Option Explicit
Dim fso, shell, baseDir, target, linkPath, startup, lnk

Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

baseDir = Left(WScript.ScriptFullName, InStrRev(WScript.ScriptFullName, "\"))
target = baseDir & "watcher.vbs"

If Not fso.FileExists(target) Then
    MsgBox "找不到 watcher.vbs，请把 INSTALL.vbs 和 watcher.vbs 放在同一目录。", 16, "安装失败"
    WScript.Quit
End If

startup = shell.SpecialFolders("Startup")
linkPath = startup & "\TerrariaAutoInject.lnk"

Set lnk = shell.CreateShortcut(linkPath)
lnk.TargetPath = "wscript.exe"
lnk.Arguments = """" & target & """"
lnk.Description = "Terraria auto-inject watcher"
lnk.WindowStyle = 0
lnk.Save

' 同时立即启动一份守护
shell.Run "wscript.exe """ & target & """", 0, False

MsgBox "已安装开机自动注入。" & vbCrLf & vbCrLf & _
       "以后只要启动 Terraria（Steam 或桌面图标），补丁会自动注入。" & vbCrLf & _
       "启动项位置：" & linkPath & vbCrLf & vbCrLf & _
       "日志：" & baseDir & "auto-inject.log", 64, "完成"
