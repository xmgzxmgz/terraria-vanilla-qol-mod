' ============================================================
' Terraria 自动注入守护脚本 (VBScript)
' 每 5 秒检查 Terraria 进程；发现新进程且未注入过时，自动调用 TerrariaLoader.exe
' 记录已注入 PID 到 injected-pids.txt，避免重复注入；进程退出后清除记录以便下次再注入
' 日志：auto-inject.log
' ============================================================
Option Explicit

Dim fso, shell
Set fso = CreateObject("Scripting.FileSystemObject")
Set shell = CreateObject("WScript.Shell")

Dim baseDir, loaderExe, logPath, statePath
baseDir = Left(WScript.ScriptFullName, InStrRev(WScript.ScriptFullName, "\"))
Dim parentDir
parentDir = Left(Left(baseDir, Len(baseDir) - 1), InStrRev(Left(baseDir, Len(baseDir) - 1), "\"))
loaderExe = parentDir & "TerrariaLoader.exe"
logPath = baseDir & "auto-inject.log"
statePath = baseDir & "injected-pids.txt"

Sub LogLine(msg)
    Dim ts
    Set ts = fso.OpenTextFile(logPath, 8, True)
    ts.WriteLine Year(Now) & "-" & Right("0" & Month(Now), 2) & "-" & Right("0" & Day(Now), 2) & " " & _
                 Right("0" & Hour(Now), 2) & ":" & Right("0" & Minute(Now), 2) & ":" & Right("0" & Second(Now), 2) & " " & msg
    ts.Close
End Sub

Function LoadInjected()
    Dim d, ts, line
    Set d = CreateObject("Scripting.Dictionary")
    If fso.FileExists(statePath) Then
        Set ts = fso.OpenTextFile(statePath, 1, False)
        Do While Not ts.AtEndOfStream
            line = Trim(ts.ReadLine)
            If IsNumeric(line) Then d(CLng(line)) = True
        Loop
        ts.Close
    End If
    Set LoadInjected = d
End Function

Sub SaveInjected(d)
    Dim ts, k
    Set ts = fso.OpenTextFile(statePath, 2, True)
    For Each k In d.Keys
        ts.WriteLine CStr(k)
    Next
    ts.Close
End Sub

Dim injected
Set injected = LoadInjected()

LogLine "=== watcher started ==="
LogLine "loader=" & loaderExe

Do While True
    WScript.Sleep 5000

    If Not fso.FileExists(loaderExe) Then
        LogLine "loader missing: " & loaderExe
    Else
        ' 用 WMI 查 Terraria.exe 进程 PID
        Dim wmi, procs, p
        Set wmi = GetObject("winmgmts:\\.\root\cimv2")
        Set procs = wmi.ExecQuery("SELECT ProcessId FROM Win32_Process WHERE Name='Terraria.exe'")

        Dim alive
        Set alive = CreateObject("Scripting.Dictionary")

        For Each p In procs
            Dim pid_
            pid_ = CLng(p.ProcessId)
            alive(pid_) = True

            If Not injected.Exists(pid_) Then
                LogLine "new Terraria PID=" & pid_ & ", wait 10s for readiness"
                WScript.Sleep 10000

                ' 复查进程是否还活着
                Dim check
                Set check = wmi.ExecQuery("SELECT ProcessId FROM Win32_Process WHERE ProcessId=" & pid_)
                If check.Count > 0 Then
                    ' 调用 Loader（0=隐藏窗口, True=等待完成）
                    Dim rc
                    rc = shell.Run("""" & loaderExe & """", 0, True)
                    LogLine "injected PID=" & pid_ & " loader rc=" & rc
                Else
                    LogLine "PID=" & pid_ & " exited before injection"
                End If

                injected(pid_) = True
            End If
        Next

        ' 清理已退出的 PID
        Dim k, toRemove
        Set toRemove = CreateObject("Scripting.Dictionary")
        For Each k In injected.Keys
            If Not alive.Exists(k) Then toRemove(k) = True
        Next
        For Each k In toRemove.Keys
            injected.Remove(k)
            LogLine "PID=" & k & " exited, cleared"
        Next

        SaveInjected injected
    End If
Loop
