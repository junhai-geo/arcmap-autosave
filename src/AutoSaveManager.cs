using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ESRI.ArcGIS.ArcMapUI;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Editor;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Framework;
using ESRI.ArcGIS.Geodatabase;

namespace AutoSave108.AddIn
{
    public sealed class AutoSaveManager
    {
        private static readonly AutoSaveManager _instance = new AutoSaveManager();
        public static AutoSaveManager Instance
        {
            get { return _instance; }
        }

        [DllImport("user32.dll")]
        private static extern bool IsWindowEnabled(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        private const int VK_LBUTTON = 0x01;
        private const int VK_RBUTTON = 0x02;
        private const int VK_MBUTTON = 0x04;

        private IApplication _app;
        private IDocumentEvents_Event _docEvents;
        private Timer _timer;
        private bool _initialized;
        private bool _isSaving;
        private DateTime _nextSaveTime;

        public AutoSaveConfig Config { get; private set; }
        public DateTime? LastSaveTime { get; private set; }
        public string LastStatusMessage { get; private set; }
        public int SaveCount { get; private set; }

        public event EventHandler StateChanged;

        private AutoSaveManager()
        {
            Config = AutoSaveConfig.Load();
            LastStatusMessage = "等待 ArcMap 初始化";
            _nextSaveTime = DateTime.Now.AddMinutes(Config.IntervalMinutes);
        }

        public bool IsRunning
        {
            get { return _initialized && Config.Enabled && _timer != null && _timer.Enabled; }
        }

        public DateTime NextSaveTime
        {
            get { return _nextSaveTime; }
        }

        public void Initialize(IApplication app)
        {
            if (app == null) return;
            _app = app;

            if (_initialized) return;

            Config = AutoSaveConfig.Load();
            if (Config.AutoStartOnLaunch)
            {
                Config.Enabled = true;
            }

            _timer = new Timer();
            _timer.Interval = 5000; // 每 5 秒检查一次，支持忙时短暂延后，不丢失保存周期
            _timer.Tick += OnTimerTick;

            SubscribeDocumentEvents();

            _initialized = true;
            ResetSchedule();

            if (Config.Enabled)
            {
                _timer.Start();
                LastStatusMessage = string.Format("已自动启动（每 {0} 分钟自动保存）", Config.IntervalMinutes);
                AutoSaveLogger.Log(LastStatusMessage);
                SetStatusBarMessage(string.Format("自动保存已启动：每 {0} 分钟保存一次", Config.IntervalMinutes));
            }
            else
            {
                LastStatusMessage = "已加载（当前处于暂停状态）";
                AutoSaveLogger.Log(LastStatusMessage);
            }

            NotifyStateChanged();
        }

        public void Shutdown()
        {
            try
            {
                UnsubscribeDocumentEvents();
                if (_timer != null)
                {
                    _timer.Stop();
                    _timer.Tick -= OnTimerTick;
                    _timer.Dispose();
                    _timer = null;
                }
                _initialized = false;
                AutoSaveLogger.Log("自动保存插件已随 ArcMap 正常退出");
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("退出清理异常: " + ex.Message);
            }
        }

        private void SubscribeDocumentEvents()
        {
            try
            {
                if (_app != null && _app.Document != null)
                {
                    _docEvents = _app.Document as IDocumentEvents_Event;
                    if (_docEvents != null)
                    {
                        _docEvents.OpenDocument += OnDocumentReset;
                        _docEvents.NewDocument += OnDocumentReset;
                    }
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("绑定文档事件失败（不影响定时保存）: " + ex.Message);
            }
        }

        private void UnsubscribeDocumentEvents()
        {
            try
            {
                if (_docEvents != null)
                {
                    _docEvents.OpenDocument -= OnDocumentReset;
                    _docEvents.NewDocument -= OnDocumentReset;
                    _docEvents = null;
                }
            }
            catch
            {
            }
        }

        private void OnDocumentReset()
        {
            ResetSchedule();
            LastStatusMessage = "已切换地图文档，重新开始计时";
            NotifyStateChanged();
        }

        public void ResetSchedule()
        {
            _nextSaveTime = DateTime.Now.AddMinutes(Config.IntervalMinutes);
        }

        public void SetEnabled(bool enabled)
        {
            Config.Enabled = enabled;
            Config.Save();

            if (_timer != null)
            {
                if (enabled)
                {
                    ResetSchedule();
                    _timer.Start();
                    LastStatusMessage = string.Format("自动保存已开启（每 {0} 分钟）", Config.IntervalMinutes);
                    SetStatusBarMessage(LastStatusMessage);
                }
                else
                {
                    _timer.Stop();
                    LastStatusMessage = "自动保存已暂停";
                    SetStatusBarMessage(LastStatusMessage);
                }
            }

            AutoSaveLogger.Log(LastStatusMessage);
            NotifyStateChanged();
        }

        public void SetIntervalMinutes(int minutes)
        {
            if (minutes < 1) minutes = 1;
            if (minutes > 120) minutes = 120;

            Config.IntervalMinutes = minutes;
            Config.Save();
            ResetSchedule();

            LastStatusMessage = string.Format("自动保存间隔已更新为 {0} 分钟", minutes);
            SetStatusBarMessage(string.Format("自动保存间隔已设为 {0} 分钟（下次保存：{1}）",
                minutes, _nextSaveTime.ToString("HH:mm:ss")));
            AutoSaveLogger.Log(LastStatusMessage);
            NotifyStateChanged();
        }

        public void ApplyConfig(AutoSaveConfig newConfig)
        {
            if (newConfig == null) return;
            newConfig.Normalize();
            Config = newConfig;
            Config.Save();

            ResetSchedule();
            if (_timer != null)
            {
                if (Config.Enabled)
                {
                    if (!_timer.Enabled) _timer.Start();
                }
                else
                {
                    if (_timer.Enabled) _timer.Stop();
                }
            }

            LastStatusMessage = Config.Enabled
                ? string.Format("配置已生效：每 {0} 分钟自动保存", Config.IntervalMinutes)
                : "配置已保存（自动保存已暂停）";
            SetStatusBarMessage(LastStatusMessage);
            AutoSaveLogger.Log(LastStatusMessage);
            NotifyStateChanged();
        }

        public string GetCurrentDocumentPath()
        {
            try
            {
                if (_app == null) return string.Empty;
                ITemplates templates = _app.Templates;
                if (templates == null || templates.Count <= 0) return string.Empty;

                string candidate = templates.get_Item(templates.Count - 1);
                if (!string.IsNullOrEmpty(candidate) &&
                    candidate.EndsWith(".mxd", StringComparison.OrdinalIgnoreCase))
                {
                    return candidate;
                }
            }
            catch
            {
            }
            return string.Empty;
        }

        public bool SaveNow(bool manualTrigger)
        {
            return ExecuteSave(manualTrigger);
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (!Config.Enabled || _isSaving) return;
            if (DateTime.Now < _nextSaveTime) return;

            if (!IsSafeToAutoSave())
            {
                // 弹窗打开、鼠标拖动或正在草图数字化时延后 10 秒重试
                _nextSaveTime = DateTime.Now.AddSeconds(10);
                return;
            }

            ExecuteSave(false);
        }

        private bool IsSafeToAutoSave()
        {
            try
            {
                if (_app == null || _app.Document == null) return false;

                IApplicationStatus appStatus = _app as IApplicationStatus;
                if (appStatus != null && !appStatus.Initialized)
                {
                    return false;
                }

                IntPtr hwnd = new IntPtr(_app.hWnd);
                if (hwnd != IntPtr.Zero && !IsWindowEnabled(hwnd))
                {
                    // 有模态对话框打开（如图层属性、符号选择器、另存为等），暂缓保存
                    return false;
                }

                if ((GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0 ||
                    (GetAsyncKeyState(VK_RBUTTON) & 0x8000) != 0 ||
                    (GetAsyncKeyState(VK_MBUTTON) & 0x8000) != 0)
                {
                    // 用户正在按住鼠标操作，暂缓保存
                    return false;
                }

                IEditor editor = GetEditor();
                if (editor != null && editor.EditState == esriEditState.esriStateEditing)
                {
                    IEditSketch sketch = editor as IEditSketch;
                    if (sketch != null && sketch.Geometry != null && !sketch.Geometry.IsEmpty)
                    {
                        // 用户正在绘制编辑草图，暂缓保存
                        return false;
                    }
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private IEditor GetEditor()
        {
            try
            {
                if (_app == null) return null;
                IEditor editor = _app.FindExtensionByName("ESRI Object Editor") as IEditor;
                if (editor != null) return editor;

                UID uid = new UIDClass();
                uid.Value = "esriEditor.Editor";
                return _app.FindExtensionByCLSID(uid) as IEditor;
            }
            catch
            {
                return null;
            }
        }

        private bool ExecuteSave(bool manualTrigger)
        {
            if (_isSaving || _app == null || _app.Document == null)
            {
                return false;
            }

            _isSaving = true;
            try
            {
                string docPath = GetCurrentDocumentPath();
                string editNote = string.Empty;

                if (Config.SaveEditsInSession)
                {
                    editNote = TrySaveEditorSession();
                }

                if (!string.IsNullOrEmpty(docPath))
                {
                    // 已有路径的 .mxd 文档
                    bool isReadOnly = File.Exists(docPath) &&
                        ((File.GetAttributes(docPath) & FileAttributes.ReadOnly) != 0);

                    if (isReadOnly)
                    {
                        string backupFile = SaveBackupCopyViaArcMap(Path.GetFileNameWithoutExtension(docPath) + "_只读备份");
                        LastStatusMessage = "当前 MXD 为只读，已改为写入备份副本: " + Path.GetFileName(backupFile);
                        SetStatusBarMessage(LastStatusMessage);
                        AutoSaveLogger.Log(LastStatusMessage + " -> " + backupFile);
                    }
                    else
                    {
                        _app.SaveDocument("");

                        if (Config.EnableRollingBackup && File.Exists(docPath))
                        {
                            CreateRollingFileCopy(docPath);
                        }

                        SaveCount++;
                        LastSaveTime = DateTime.Now;
                        string prefix = manualTrigger ? "立即保存完成" : "自动保存完成";
                        LastStatusMessage = string.Format("{0} ({1}){2}",
                            prefix, LastSaveTime.Value.ToString("HH:mm:ss"), editNote);
                        SetStatusBarMessage(string.Format("{0} | 下次自动保存: {1}",
                            LastStatusMessage, DateTime.Now.AddMinutes(Config.IntervalMinutes).ToString("HH:mm:ss")));
                        AutoSaveLogger.Log(string.Format("{0}: {1}", LastStatusMessage, docPath));
                    }

                    ResetSchedule();
                    NotifyStateChanged();
                    return true;
                }
                else
                {
                    // 未命名（尚未手动保存过）的新地图文档
                    if (Config.BackupUntitledDocument)
                    {
                        int layerCount = GetFocusMapLayerCount();
                        if (layerCount > 0 || manualTrigger)
                        {
                            string backupPath = SaveBackupCopyViaArcMap("Untitled_AutoSave");
                            if (!string.IsNullOrEmpty(backupPath))
                            {
                                SaveCount++;
                                LastSaveTime = DateTime.Now;
                                LastStatusMessage = string.Format("未命名地图已安全备份 ({0}){1}",
                                    LastSaveTime.Value.ToString("HH:mm:ss"), editNote);
                                SetStatusBarMessage(string.Format("{0} -> {1}",
                                    LastStatusMessage, Path.GetFileName(backupPath)));
                                AutoSaveLogger.Log(LastStatusMessage + " -> " + backupPath);
                                ResetSchedule();
                                NotifyStateChanged();
                                return true;
                            }
                            ResetSchedule();
                            return false;
                        }
                        else
                        {
                            LastStatusMessage = "当前为空白未命名地图（无图层），已跳过保存";
                            ResetSchedule();
                            NotifyStateChanged();
                            return false;
                        }
                    }
                    else
                    {
                        LastStatusMessage = "地图尚未首次保存，跳过自动保存";
                        if (manualTrigger)
                        {
                            SetStatusBarMessage("请先手动保存一次地图文件（.mxd），或在设置中勾选未命名地图备份");
                        }
                        ResetSchedule();
                        NotifyStateChanged();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LastStatusMessage = "自动保存遇到异常（详情见日志）: " + ex.Message;
                AutoSaveLogger.Log("执行保存失败: " + ex.ToString());
                SetStatusBarMessage("自动保存失败，将在下一周期重试（详见日志）");
                ResetSchedule();
                NotifyStateChanged();
                return false;
            }
            finally
            {
                _isSaving = false;
            }
        }

        private string TrySaveEditorSession()
        {
            try
            {
                IEditor editor = GetEditor();
                if (editor != null &&
                    editor.EditState == esriEditState.esriStateEditing &&
                    editor.HasEdits())
                {
                    IWorkspace ws = editor.EditWorkspace;
                    if (ws != null)
                    {
                        editor.StopEditing(true);
                        editor.StartEditing(ws);
                        AutoSaveLogger.Log("已自动保存编辑会话中的要素修改");
                        return " [含要素编辑]";
                    }
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("自动保存编辑会话失败: " + ex.Message);
            }
            return string.Empty;
        }

        private int GetFocusMapLayerCount()
        {
            try
            {
                IMxDocument mxDoc = _app.Document as IMxDocument;
                if (mxDoc != null && mxDoc.FocusMap != null)
                {
                    return mxDoc.FocusMap.LayerCount;
                }
            }
            catch
            {
            }
            return 0;
        }

        private string EnsureBackupFolder()
        {
            string folder = Config.BackupFolder;
            if (string.IsNullOrWhiteSpace(folder))
            {
                folder = AutoSaveConfig.GetDefaultBackupFolder();
            }
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
            return folder;
        }

        private string SanitizePrefix(string rawName)
        {
            if (string.IsNullOrWhiteSpace(rawName)) return "Map";
            char[] invalid = Path.GetInvalidFileNameChars();
            string cleaned = new string(rawName.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
            return string.IsNullOrWhiteSpace(cleaned) ? "Map" : cleaned;
        }

        private string SaveBackupCopyViaArcMap(string namePrefix)
        {
            string folder = EnsureBackupFolder();
            string safePrefix = SanitizePrefix(namePrefix);
            string fileName = string.Format("{0}_{1}.mxd", safePrefix, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
            string targetPath = Path.Combine(folder, fileName);

            // saveAsCopy = true：静默写入新路径，不改变当前文档标题，不弹出覆盖确认窗口
            _app.SaveAsDocument(targetPath, true);
            PruneOldBackups(folder, safePrefix + "_*.mxd");
            return targetPath;
        }

        private void CreateRollingFileCopy(string sourceMxdPath)
        {
            try
            {
                string folder = EnsureBackupFolder();
                string safePrefix = SanitizePrefix(Path.GetFileNameWithoutExtension(sourceMxdPath)) + "_Backup";
                string fileName = string.Format("{0}_{1}.mxd", safePrefix, DateTime.Now.ToString("yyyyMMdd_HHmmss"));
                string targetPath = Path.Combine(folder, fileName);

                File.Copy(sourceMxdPath, targetPath, true);
                PruneOldBackups(folder, safePrefix + "_*.mxd");
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("生成历史备份副本失败: " + ex.Message);
            }
        }

        private void PruneOldBackups(string folder, string pattern)
        {
            try
            {
                List<FileInfo> files = new DirectoryInfo(folder)
                    .GetFiles(pattern)
                    .OrderByDescending(f => f.LastWriteTimeUtc)
                    .ToList();

                for (int i = Config.MaxBackupFiles; i < files.Count; i++)
                {
                    try
                    {
                        files[i].Delete();
                    }
                    catch
                    {
                    }
                }
            }
            catch
            {
            }
        }

        private void SetStatusBarMessage(string message)
        {
            if (!Config.ShowStatusBarMessage || _app == null) return;
            try
            {
                IStatusBar statusBar = _app.StatusBar;
                if (statusBar != null)
                {
                    statusBar.set_Message(0, message);
                }
            }
            catch
            {
            }
        }

        private void NotifyStateChanged()
        {
            EventHandler handler = StateChanged;
            if (handler != null)
            {
                try
                {
                    handler(this, EventArgs.Empty);
                }
                catch
                {
                }
            }
        }
    }
}
