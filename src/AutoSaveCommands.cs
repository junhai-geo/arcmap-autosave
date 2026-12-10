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
        private static readonly int[] PresetMinutes = new int[] { 1, 2, 3, 5, 10, 15, 30, 60 };
        private readonly Dictionary<int, int> _minutesToCookie = new Dictionary<int, int>();
        private int _customCookie = -1;
        private bool _updatingSelection;
        private bool _syncedAfterHook;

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
                _minutesToCookie.Clear();
                _customCookie = -1;

                foreach (int m in PresetMinutes)
                {
                    int cookie = this.Add(string.Format("每 {0} 分钟", m), m);
                    _minutesToCookie[m] = cookie;
                }

                SyncFromConfig();
            }
            finally
            {
                _updatingSelection = false;
            }
        }

        private void OnManagerStateChanged(object sender, EventArgs e)
        {
            SyncFromConfig();
        }

        private void SyncFromConfig()
        {
            if (_updatingSelection) return;
            _updatingSelection = true;
            try
            {
                int minutes = AutoSaveManager.Instance.Config.IntervalMinutes;
                int cookie;
                if (_minutesToCookie.TryGetValue(minutes, out cookie))
                {
                    this.Select(cookie);
                }
                else
                {
                    if (_customCookie != -1)
                    {
                        try { this.Remove(_customCookie); } catch { }
                        _customCookie = -1;
                    }
                    _customCookie = this.Add(string.Format("每 {0} 分钟", minutes), minutes);
                    this.Select(_customCookie);
                }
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
            EnsureInitialized();
            try
            {
                ESRI.ArcGIS.Desktop.AddIns.ComboBox.Item item = this.GetItem(cookie);
                if (item != null && item.Tag is int)
                {
                    int minutes = (int)item.Tag;
                    AutoSaveManager.Instance.SetIntervalMinutes(minutes);
                }
            }
            catch (Exception ex)
            {
                AutoSaveLogger.Log("切换保存间隔失败: " + ex.Message);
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

            using (SettingsForm form = new SettingsForm())
            {
                IWin32Window owner = null;
                if (app != null && app.hWnd != 0)
                {
                    owner = new WindowHandleWrapper(new IntPtr(app.hWnd));
                }

                if (owner != null)
                {
                    form.ShowDialog(owner);
                }
                else
                {
                    form.ShowDialog();
                }
            }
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
