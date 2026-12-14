using System;
using System.IO;
using Terraria;

namespace ImproveGamePatch.Content
{
    /// <summary>
    /// 轻量触发日志：写到桌面 QoL-trigger.log，用于确认每个功能是否真的被触发。
    /// 只在功能实际生效时调用，避免刷屏（各功能自行节流）。
    /// </summary>
    public static class TriggerLog
    {
        private static string _path;
        private static readonly object Lock = new object();

        private static string Path_
        {
            get
            {
                if (_path == null)
                    _path = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                        "QoL-trigger.log");
                return _path;
            }
        }

        public static void Write(string feature, string detail = null)
        {
            try
            {
                lock (Lock)
                {
                    string who = Main.LocalPlayer != null ? Main.LocalPlayer.name : "?";
                    File.AppendAllText(Path_,
                        DateTime.Now.ToString("HH:mm:ss") + " [" + feature + "] " +
                        (detail ?? "triggered") + " (by " + who + ")" + Environment.NewLine);
                }
            }
            catch { }
        }
    }
}
