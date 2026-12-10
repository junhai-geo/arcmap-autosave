using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace AutoSave108.AddIn
{
    [Serializable]
    public class AutoSaveConfig
    {
        public bool AutoStartOnLaunch { get; set; }
        public bool Enabled { get; set; }
        public int IntervalMinutes { get; set; }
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
            if (IntervalMinutes < 1) IntervalMinutes = 1;
            if (IntervalMinutes > 120) IntervalMinutes = 120;
            if (MaxBackupFiles < 1) MaxBackupFiles = 1;
            if (MaxBackupFiles > 30) MaxBackupFiles = 30;
            if (string.IsNullOrWhiteSpace(BackupFolder))
            {
                BackupFolder = GetDefaultBackupFolder();
            }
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
