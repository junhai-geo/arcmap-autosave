using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace AutoSave108.AddIn
{
    [Serializable]
    public class AutoSaveConfig
    {
        public const int MinIntervalSeconds = 1;
        public const int MaxIntervalSeconds = 86400; // 最长 24 小时

        public bool AutoStartOnLaunch { get; set; }
        public bool Enabled { get; set; }
        private int yushangIntervalSeconds = 300;
        private bool yushangHasExplicitSeconds;
        public int IntervalSeconds
        {
            get { return yushangIntervalSeconds; }
            set { yushangIntervalSeconds = value; yushangHasExplicitSeconds = true; }
        }
        public int IntervalMinutes { get; set; } // 保留字段以兼容 1.0 旧配置文件
        public bool BackupUntitledDocument { get; set; }
        public bool EnableRollingBackup { get; set; }
        public int MaxBackupFiles { get; set; }
        public bool SaveEditsInSession { get; set; }
        public bool ShowStatusBarMessage { get; set; }
        public string BackupFolder { get; set; }

        public AutoSaveConfig()
        {
            AutoStartOnLaunch = true;
            Enabled = true;
            IntervalMinutes = 5;
            BackupUntitledDocument = true;
            EnableRollingBackup = false;
            MaxBackupFiles = 5;
            SaveEditsInSession = false;
            ShowStatusBarMessage = true;
            BackupFolder = GetDefaultBackupFolder();
        }

        public static string GetConfigDirectory()
        {
            string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appData, "ArcGIS108AutoSave");
        }

        public static string GetConfigFilePath()
        {
            return Path.Combine(GetConfigDirectory(), "config.xml");
        }

        public static string GetLogFilePath()
        {
            return Path.Combine(GetConfigDirectory(), "autosave.log");
        }

        public static string GetDefaultBackupFolder()
        {
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(Path.Combine(docs, "ArcGIS"), "AutoSaveBackups");
        }

        public void Normalize()
        {
            // XmlSerializer invokes the constructor before reading old XML.
            // Track presence rather than treating the constructor's 300 seconds as explicit.
            if (!yushangHasExplicitSeconds)
                IntervalSeconds = (int)Math.Min(MaxIntervalSeconds, Math.Max(1L, IntervalMinutes) * 60L);

            if (IntervalSeconds < MinIntervalSeconds) IntervalSeconds = MinIntervalSeconds;
            if (IntervalSeconds > MaxIntervalSeconds) IntervalSeconds = MaxIntervalSeconds;
            IntervalMinutes = Math.Max(1, (int)Math.Round(IntervalSeconds / 60.0));

            if (MaxBackupFiles < 1) MaxBackupFiles = 1;
            if (MaxBackupFiles > 30) MaxBackupFiles = 30;
            if (string.IsNullOrWhiteSpace(BackupFolder))
            {
                BackupFolder = GetDefaultBackupFolder();
            }
        }

        public static string FormatInterval(int totalSeconds)
        {
            if (totalSeconds < MinIntervalSeconds) totalSeconds = MinIntervalSeconds;
            int hours = totalSeconds / 3600;
            int mins = (totalSeconds % 3600) / 60;
            int secs = totalSeconds % 60;

            StringBuilder sb = new StringBuilder();
            if (hours > 0)
            {
                sb.Append(hours).Append(" 小时");
            }
            if (mins > 0)
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(mins).Append(secs > 0 || hours > 0 ? " 分" : " 分钟");
            }
            if (secs > 0 || sb.Length == 0)
            {
                if (sb.Length > 0) sb.Append(" ");
                sb.Append(secs).Append(" 秒");
            }
            return sb.ToString();
        }

        /// <summary>
        /// 解析用户自由输入的间隔文本，支持：
        /// "10秒"、"10s"、"10"（纯数字默认按秒）、"5分钟"、"5分"、"5m"、
        /// "1.5分钟"、"1分30秒"、"1m30s"、"01:30"、"1小时"、"1h20m"、"每 10 秒" 等。
        /// </summary>
        private static readonly Regex yushangIntervalPattern = new Regex(
            @"(\d+(?:\.\d+)?)(小时钟|小时|时|hours|hour|hrs|hr|h|分钟|分|minutes|minute|mins|min|m|秒钟|秒|seconds|second|secs|sec|s)");

        public static bool TryParseInterval(string yushangRawInput, out int yushangTotalSeconds)
        {
            yushangTotalSeconds = 0;
            if (string.IsNullOrWhiteSpace(yushangRawInput) || yushangRawInput.Length > 1024) return false;
            string yushangText = yushangRawInput.Trim();
            if (yushangText.StartsWith("每")) yushangText = yushangText.Substring(1).Trim();
            yushangText = yushangText.Replace("：", ":").Replace(" ", "").ToLowerInvariant();
            if (yushangText.Length == 0) return false;

            // mm:ss or hh:mm:ss; subordinate components must be 0..59.
            if (yushangText.Contains(":"))
            {
                string[] yushangParts = yushangText.Split(':');
                if (yushangParts.Length != 2 && yushangParts.Length != 3) return false;
                long yushangSum = 0;
                for (int yushangIndex = 0; yushangIndex < yushangParts.Length; yushangIndex++)
                {
                    int yushangPart;
                    if (!int.TryParse(yushangParts[yushangIndex], NumberStyles.None,
                        CultureInfo.InvariantCulture, out yushangPart) ||
                        (yushangIndex > 0 && yushangPart > 59)) return false;
                    yushangSum = yushangSum * 60L + yushangPart;
                }
                return YushangTryNormalizeSeconds(yushangSum, out yushangTotalSeconds);
            }

            double yushangNumber;
            if (double.TryParse(yushangText, NumberStyles.Float, CultureInfo.InvariantCulture, out yushangNumber))
                return YushangTryNormalizeSeconds(yushangNumber, out yushangTotalSeconds);

            int yushangPosition = 0;
            double yushangSumSeconds = 0;
            foreach (Match yushangMatch in yushangIntervalPattern.Matches(yushangText))
            {
                if (yushangMatch.Index != yushangPosition) return false;
                yushangPosition += yushangMatch.Length;
                double yushangValue;
                if (!double.TryParse(yushangMatch.Groups[1].Value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out yushangValue)) return false;
                string yushangUnit = yushangMatch.Groups[2].Value;
                if (yushangUnit.StartsWith("h") || yushangUnit.StartsWith("小时") || yushangUnit == "时")
                    yushangSumSeconds += yushangValue * 3600.0;
                else if (yushangUnit.StartsWith("m") || yushangUnit.StartsWith("分"))
                    yushangSumSeconds += yushangValue * 60.0;
                else
                    yushangSumSeconds += yushangValue;
            }
            return yushangPosition == yushangText.Length &&
                YushangTryNormalizeSeconds(yushangSumSeconds, out yushangTotalSeconds);
        }

        private static bool YushangTryNormalizeSeconds(double yushangValue, out int yushangSeconds)
        {
            yushangSeconds = 0;
            if (double.IsNaN(yushangValue) || double.IsInfinity(yushangValue) || yushangValue <= 0) return false;
            // Clamp before casting: large finite values must not overflow to one second.
            yushangSeconds = (int)Math.Max(MinIntervalSeconds,
                Math.Min(MaxIntervalSeconds, Math.Round(yushangValue, MidpointRounding.ToEven)));
            return true;
        }

        public static AutoSaveConfig Load()
        {
            try
            {
                string path = GetConfigFilePath();
                if (File.Exists(path))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AutoSaveConfig));
                    using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    {
                        AutoSaveConfig loaded = serializer.Deserialize(fs) as AutoSaveConfig;
                        if (loaded != null)
                        {
                            loaded.Normalize();
                            return loaded;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("读取配置文件失败，将使用默认设置: " + ex.Message);
            }

            AutoSaveConfig cfg = new AutoSaveConfig();
            cfg.Normalize();
            cfg.Save();
            return cfg;
        }

        public void Save()
        {
            try
            {
                Normalize();
                string dir = GetConfigDirectory();
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string path = GetConfigFilePath();
                XmlSerializer serializer = new XmlSerializer(typeof(AutoSaveConfig));
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.Read))
                {
                    serializer.Serialize(fs, this);
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("保存配置文件失败: " + ex.Message);
            }
        }
    }

    public static class AutoSaveLogger
    {
        private static readonly object SyncRoot = new object();
        private const long MaxLogBytes = 512 * 1024;

        public static void Log(string message)
        {
            try
            {
                lock (SyncRoot)
                {
                    string dir = AutoSaveConfig.GetConfigDirectory();
                    if (!Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }

                    string logPath = AutoSaveConfig.GetLogFilePath();
                    if (File.Exists(logPath))
                    {
                        FileInfo fi = new FileInfo(logPath);
                        if (fi.Length > MaxLogBytes)
                        {
                            string oldPath = logPath + ".old";
                            if (File.Exists(oldPath))
                            {
                                File.Delete(oldPath);
                            }
                            File.Move(logPath, oldPath);
                        }
                    }

                    string line = string.Format("[{0}] {1}{2}",
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        message,
                        Environment.NewLine);
                    File.AppendAllText(logPath, line, Encoding.UTF8);
                }
            }
            catch
            {
                // 日志写入异常绝不影响 ArcMap 正常运行
            }
        }
    }
}
