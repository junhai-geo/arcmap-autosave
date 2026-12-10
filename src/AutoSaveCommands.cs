using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ESRI.ArcGIS.Desktop.AddIns;
using ESRI.ArcGIS.Framework;

namespace AutoSave108.AddIn
{
    public class ToggleAutoSaveButton : ESRI.ArcGIS.Desktop.AddIns.Button
    {
        public ToggleAutoSaveButton()
        {
        }

        private void EnsureInitialized()
        {
            IApplication app = this.Hook as IApplication;
            if (app != null)
            {
                AutoSaveManager.Instance.Initialize(app);
            }
        }

        protected override void OnClick()
        {
            EnsureInitialized();
            bool nextState = !AutoSaveManager.Instance.Config.Enabled;
            AutoSaveManager.Instance.SetEnabled(nextState);
            this.Checked = nextState;
        }

        protected override void OnUpdate()
        {
            EnsureInitialized();
            this.Enabled = true;
            this.Checked = AutoSaveManager.Instance.Config.Enabled;
        }
    }

    public class IntervalComboBox : ESRI.ArcGIS.Desktop.AddIns.ComboBox
    {
        private static readonly int[] PresetSeconds = new int[] { 10, 30, 60, 180, 300, 600, 900, 1800 };
        private const int CustomDialogTag = -999;

        private readonly Dictionary<int, int> _secondsToCookie = new Dictionary<int, int>();
        private int _customItemCookie = -1;
        private int _openDialogCookie = -1;
        private bool _updatingSelection;
        private bool _syncedAfterHook;
        private string _latestEditText = string.Empty;
        private bool yushangIsEditing;

        public IntervalComboBox()
        {
            PopulateItems();
            AutoSaveManager.Instance.StateChanged += OnManagerStateChanged;
        }

        private void EnsureInitialized()
        {
            IApplication app = this.Hook as IApplication;
            if (app != null)
            {
                AutoSaveManager.Instance.Initialize(app);
            }
        }

        private void PopulateItems()
        {
            _updatingSelection = true;
            try
            {
                this.Clear();
                _secondsToCookie.Clear();
                _customItemCookie = -1;

                foreach (int sec in PresetSeconds)
                {
                    string label = "每 " + AutoSaveConfig.FormatInterval(sec);
                    int cookie = this.Add(label, sec);
                    _secondsToCookie[sec] = cookie;
                }

                _openDialogCookie = this.Add("自定义设置...", CustomDialogTag);
                SyncFromConfig();
            }
            finally
            {
                _updatingSelection = false;
            }
        }

        private void OnManagerStateChanged(object sender, EventArgs e)
        {
            if (!yushangIsEditing) SyncFromConfig();
        }

        private void SyncFromConfig()
        {
            if (_updatingSelection) return;
            _updatingSelection = true;
            try
            {
                int seconds = AutoSaveManager.Instance.Config.IntervalSeconds;
                string displayText = "每 " + AutoSaveConfig.FormatInterval(seconds);
                int cookie;
                if (_secondsToCookie.TryGetValue(seconds, out cookie))
                {
                    this.Select(cookie);
                }
                else
                {
                    if (_customItemCookie != -1)
                    {
                        try { this.Remove(_customItemCookie); } catch { }
                        _customItemCookie = -1;
                    }
                    _customItemCookie = this.Add(displayText, seconds);
                    this.Select(_customItemCookie);
                }

                try { this.Value = displayText; } catch { }
                _latestEditText = displayText;
            }
            catch
            {
            }
            finally
            {
                _updatingSelection = false;
            }
        }

        protected override void OnSelChange(int cookie)
        {
            if (_updatingSelection || cookie == -1) return;
            yushangIsEditing = false;
            EnsureInitialized();
            try
            {
                ESRI.ArcGIS.Desktop.AddIns.ComboBox.Item item = this.GetItem(cookie);
                if (item != null && item.Tag is int)
                {
                    int sec = (int)item.Tag;
                    if (sec == CustomDialogTag)
                    {
                        SyncFromConfig();
                        AutoSaveManager.Instance.OpenSettingsDialog();
                        return;
                    }
                    AutoSaveManager.Instance.SetIntervalSeconds(sec);
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("切换保存间隔失败: " + ex.Message);
            }
        }

        protected override void OnEditChange(string editString)
        {
            if (_updatingSelection) return;
            _latestEditText = editString ?? string.Empty;
            yushangIsEditing = true;
        }

        protected override void OnEnter()
        {
            if (_updatingSelection) return;
            EnsureInitialized();

            string input = yushangIsEditing ? _latestEditText : this.Value;
            yushangIsEditing = false;
            int parsedSeconds;
            if (AutoSaveConfig.TryParseInterval(input, out parsedSeconds))
            {
                AutoSaveManager.Instance.SetIntervalSeconds(parsedSeconds);
            }
            else
            {
                AutoSaveManager.Instance.ShowStatusHint("格式无法识别，请输入如：5秒、30s、2分钟、1分30秒 或 01:30 后按回车");
                SyncFromConfig();
            }
        }

        protected override void OnUpdate()
        {
            EnsureInitialized();
            if (!_syncedAfterHook && this.Hook != null)
            {
                _syncedAfterHook = true;
                SyncFromConfig();
            }
            this.Enabled = true;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                AutoSaveManager.Instance.StateChanged -= OnManagerStateChanged;
            }
            base.Dispose(disposing);
        }
    }

    public class SaveNowButton : ESRI.ArcGIS.Desktop.AddIns.Button
    {
        public SaveNowButton()
        {
        }

        protected override void OnClick()
        {
            IApplication app = this.Hook as IApplication;
            if (app != null)
            {
                AutoSaveManager.Instance.Initialize(app);
            }
            AutoSaveManager.Instance.SaveNow(true);
        }

        protected override void OnUpdate()
        {
            this.Enabled = (this.Hook != null);
        }
    }

    public class SettingsButton : ESRI.ArcGIS.Desktop.AddIns.Button
    {
        public SettingsButton()
        {
        }

        protected override void OnClick()
        {
            IApplication app = this.Hook as IApplication;
            if (app != null)
            {
                AutoSaveManager.Instance.Initialize(app);
            }
            AutoSaveManager.Instance.OpenSettingsDialog();
        }

        protected override void OnUpdate()
        {
            this.Enabled = (this.Hook != null);
        }
    }

    internal class WindowHandleWrapper : IWin32Window
    {
        private readonly IntPtr _hwnd;
        public WindowHandleWrapper(IntPtr handle)
        {
            _hwnd = handle;
        }
        public IntPtr Handle
        {
            get { return _hwnd; }
        }
    }
}
