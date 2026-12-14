' 卸载开机自动注入：删除启动文件夹快捷方式 + 结束守护进程
Option Explicit
Dim fso, shell, startup, linkPath, wmi, procs, p

Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

startup = shell.SpecialFolders("Startup")
linkPath = startup & "\TerrariaAutoInject.lnk"

If fso.FileExists(linkPath) Then
    fso.DeleteFile linkPath, True
End If

' 结束所有运行中的 watcher.vbs（wscript 进程里命令行含 watcher.vbs 的）
On Error Resume Next
Set wmi = GetObject("winmgmts:\\.\root\cimv2")
Set procs = wmi.ExecQuery("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name='wscript.exe'")
For Each p In procs
    If InStr(1, p.CommandLine, "watcher.vbs", vbTextCompare) > 0 Then
        shell.Run "taskkill /F /PID " & p.ProcessId, 0, True
    End If
Next
On Error GoTo 0

MsgBox "已卸载开机自动注入（启动项已删除，守护已停止）。", 64, "完成"
