using System;
using System.IO;
using System.Xml.Serialization;
using AutoSave108.AddIn;

internal static class YushangConfigTests
{
    private static int yushangCount;
    private static void YushangAssert(bool yushangCondition, string yushangMessage)
    {
        if (!yushangCondition) throw new InvalidOperationException(yushangMessage);
        yushangCount++;
    }

    private static int Main()
    {
        try
        {
            AutoSaveConfig yushangConfig = new AutoSaveConfig();
            YushangAssert(yushangConfig.Enabled && yushangConfig.AutoStartOnLaunch, "Default startup");
            YushangAssert(yushangConfig.IntervalMinutes == 5, "Default interval");
            YushangAssert(yushangConfig.BackupUntitledDocument, "Untitled default");
            YushangAssert(!yushangConfig.EnableRollingBackup && !yushangConfig.SaveEditsInSession, "Opt-in settings");
            YushangAssert(yushangConfig.MaxBackupFiles == 5, "Retention default");
            YushangAssert(yushangConfig.ShowStatusBarMessage, "Status default");
            yushangConfig.IntervalMinutes = -1;
            yushangConfig.MaxBackupFiles = 0;
            yushangConfig.BackupFolder = " ";
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalMinutes == 1 && yushangConfig.MaxBackupFiles == 1, "Lower bounds");
            YushangAssert(yushangConfig.BackupFolder == AutoSaveConfig.GetDefaultBackupFolder(), "Folder fallback");
            yushangConfig.IntervalMinutes = 999;
            yushangConfig.MaxBackupFiles = 999;
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalMinutes == 120 && yushangConfig.MaxBackupFiles == 30, "Upper bounds");
            yushangConfig.IntervalMinutes = 17;
            yushangConfig.MaxBackupFiles = 8;
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalMinutes == 17 && yushangConfig.MaxBackupFiles == 8, "Custom values");
            XmlSerializer yushangSerializer = new XmlSerializer(typeof(AutoSaveConfig));
            using (StringWriter yushangWriter = new StringWriter())
            {
                yushangSerializer.Serialize(yushangWriter, yushangConfig);
                using (StringReader yushangReader = new StringReader(yushangWriter.ToString()))
                {
                    AutoSaveConfig yushangRoundTrip = (AutoSaveConfig)yushangSerializer.Deserialize(yushangReader);
                    YushangAssert(yushangRoundTrip.IntervalMinutes == 17 && yushangRoundTrip.MaxBackupFiles == 8, "XML round trip");
                    YushangAssert(yushangRoundTrip.BackupFolder == yushangConfig.BackupFolder, "Folder round trip");
                }
            }
            Console.WriteLine("CONFIG PASS: " + yushangCount + " assertions; no user settings written.");
            return 0;
        }
        catch (Exception yushangError)
        {
            Console.Error.WriteLine(yushangError);
            return 1;
        }
    }
}
