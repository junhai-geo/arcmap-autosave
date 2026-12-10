using System;
using System.Globalization;
using System.IO;
using System.Threading;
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
    private static AutoSaveConfig YushangDeserialize(string yushangXml)
    {
        using (StringReader yushangReader = new StringReader(yushangXml))
        {
            AutoSaveConfig yushangResult = (AutoSaveConfig)new XmlSerializer(typeof(AutoSaveConfig)).Deserialize(yushangReader);
            yushangResult.Normalize();
            return yushangResult;
        }
    }
    private static void YushangParse(string yushangText, int yushangExpected)
    {
        int yushangActual;
        YushangAssert(AutoSaveConfig.TryParseInterval(yushangText, out yushangActual) && yushangActual == yushangExpected,
            "Parse: " + yushangText + " expected " + yushangExpected + " got " + yushangActual);
    }
    private static int Main()
    {
        CultureInfo yushangOriginalCulture = Thread.CurrentThread.CurrentCulture;
        try
        {
            AutoSaveConfig yushangConfig = new AutoSaveConfig();
            YushangAssert(yushangConfig.Enabled && yushangConfig.AutoStartOnLaunch, "Default startup");
            YushangAssert(yushangConfig.IntervalSeconds == 300 && yushangConfig.IntervalMinutes == 5, "Default interval");
            YushangAssert(yushangConfig.BackupUntitledDocument, "Untitled default");
            YushangAssert(!yushangConfig.EnableRollingBackup && !yushangConfig.SaveEditsInSession, "Opt-in settings");
            YushangAssert(yushangConfig.MaxBackupFiles == 5 && yushangConfig.ShowStatusBarMessage, "Other defaults");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalMinutes>17</IntervalMinutes></AutoSaveConfig>").IntervalSeconds == 1020, "Legacy 17-minute migration");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalMinutes>1</IntervalMinutes></AutoSaveConfig>").IntervalSeconds == 60, "Legacy 1-minute migration");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalMinutes>2147483647</IntervalMinutes></AutoSaveConfig>").IntervalSeconds == 86400, "Legacy overflow protection");
            YushangAssert(YushangDeserialize("<AutoSaveConfig/>").IntervalSeconds == 300, "Empty XML defaults");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalMinutes>0</IntervalMinutes></AutoSaveConfig>").IntervalSeconds == 60, "Invalid legacy minimum");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalSeconds>15</IntervalSeconds><IntervalMinutes>17</IntervalMinutes></AutoSaveConfig>").IntervalSeconds == 15, "Seconds take priority");
            YushangAssert(YushangDeserialize("<AutoSaveConfig><IntervalMinutes>17</IntervalMinutes><IntervalSeconds>15</IntervalSeconds></AutoSaveConfig>").IntervalSeconds == 15, "XML order independent");
            yushangConfig.IntervalSeconds = -1;
            yushangConfig.MaxBackupFiles = 0;
            yushangConfig.BackupFolder = " ";
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalSeconds == 1 && yushangConfig.MaxBackupFiles == 1, "Lower bounds");
            YushangAssert(yushangConfig.BackupFolder == AutoSaveConfig.GetDefaultBackupFolder(), "Folder fallback");
            yushangConfig.IntervalSeconds = int.MaxValue;
            yushangConfig.MaxBackupFiles = 999;
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalSeconds == 86400 && yushangConfig.MaxBackupFiles == 30, "Upper bounds");
            yushangConfig.IntervalSeconds = 91;
            yushangConfig.MaxBackupFiles = 8;
            yushangConfig.Normalize();
            yushangConfig.Normalize();
            YushangAssert(yushangConfig.IntervalSeconds == 91 && yushangConfig.MaxBackupFiles == 8, "Repeated normalization");
            using (StringWriter yushangWriter = new StringWriter())
            {
                new XmlSerializer(typeof(AutoSaveConfig)).Serialize(yushangWriter, yushangConfig);
                AutoSaveConfig yushangRoundTrip = YushangDeserialize(yushangWriter.ToString());
                YushangAssert(yushangRoundTrip.IntervalSeconds == 91 && yushangRoundTrip.MaxBackupFiles == 8, "XML round trip");
                YushangAssert(yushangRoundTrip.BackupFolder == yushangConfig.BackupFolder, "Folder round trip");
            }
            string[] yushangInputs = { "5秒", "10s", "15", "2分", "5分钟", "1.5分钟", "3m", "1分30秒", "1m30s", "01:30", "1小时", "1h20m", "每 10 秒", "1:02:03", "01：30", "2hours", "2hour", "2hrs", "2hr", "2minutes", "2minute", "2mins", "2min", "2seconds", "2second", "2secs", "2sec", "1小时钟", " 10S ", "0.1s", "2.5", "3.5", "9999999999", "2147483647:00", "2147483647:00:00", "9999999999小时", "24h", "25h", "1e100" };
            int[] yushangExpected = { 5, 10, 15, 120, 300, 90, 180, 90, 90, 90, 3600, 4800, 10, 3723, 90, 7200, 7200, 7200, 7200, 120, 120, 120, 120, 2, 2, 2, 2, 3600, 10, 1, 2, 4, 86400, 86400, 86400, 86400, 86400, 86400, 86400 };
            for (int yushangIndex = 0; yushangIndex < yushangInputs.Length; yushangIndex++) YushangParse(yushangInputs[yushangIndex], yushangExpected[yushangIndex]);
            string[] yushangInvalid = { null, "", " ", "每", "0", "-1", "0秒", "00:00", "0:0:0", "-1:30", "1:60", "1:60:00", "1:00:60", "1:2:3:4", "abc10s", "10sabc", "1,5m", "NaN", "Infinity", "-Infinity", "1e309", "1..5s", "1m-30s" };
            foreach (string yushangInput in yushangInvalid)
            {
                int yushangActual;
                YushangAssert(!AutoSaveConfig.TryParseInterval(yushangInput, out yushangActual) && yushangActual == 0, "Invalid input: " + yushangInput);
            }
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            YushangParse("1.5minutes", 90);
            YushangAssert(AutoSaveConfig.FormatInterval(3661) == "1 小时 1 分 1 秒", "Hour format");
            YushangAssert(AutoSaveConfig.FormatInterval(300) == "5 分钟", "Minute format");
            YushangAssert(AutoSaveConfig.FormatInterval(5) == "5 秒", "Second format");
            for (int yushangSeconds = 1; yushangSeconds <= 86400; yushangSeconds++)
                YushangParse(AutoSaveConfig.FormatInterval(yushangSeconds), yushangSeconds);
            Console.WriteLine("CONFIG PASS: " + yushangCount + " assertions; no user settings written.");
            return 0;
        }
        catch (Exception yushangError) { Console.Error.WriteLine(yushangError); return 1; }
        finally { Thread.CurrentThread.CurrentCulture = yushangOriginalCulture; }
    }
}
