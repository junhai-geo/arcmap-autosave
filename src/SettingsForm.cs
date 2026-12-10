using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AutoSave108.AddIn
{
    public class SettingsForm : Form
    {
        private CheckBox _chkAutoStart;
        private CheckBox _chkEnabled;
        private NumericUpDown _numInterval;
        private CheckBox _chkBackupUntitled;
        private CheckBox _chkRollingBackup;
        private NumericUpDown _numMaxBackups;
        private CheckBox _chkSaveEdits;
        private CheckBox _chkStatusBar;
        private TextBox _txtBackupFolder;
        private Button _btnBrowseFolder;
        private Label _lblStatusSummary;
        private Button _btnOpenBackup;
        private Button _btnOpenLog;
        private Button _btnOk;
        private Button _btnCancel;

        public SettingsForm()
        {
            InitializeUi();
            LoadCurrentValues();
        }

        private void InitializeUi()
        {
            this.Text = "ArcGIS 10.8 自动保存设置";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(490, 495);
            this.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular);

            int y = 14;

            GroupBox grpCore = new GroupBox();
            grpCore.Text = "基本自动保存设置";
            grpCore.Location = new Point(14, y);
            grpCore.Size = new Size(462, 118);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = "打开 ArcMap 时自动加载并开启自动保存（推荐）";
            _chkAutoStart.Location = new Point(16, 24);
            _chkAutoStart.AutoSize = true;

            _chkEnabled = new CheckBox();
            _chkEnabled.Text = "当前启用自动定时保存";
            _chkEnabled.Location = new Point(16, 52);
            _chkEnabled.AutoSize = true;

            Label lblInterval = new Label();
            lblInterval.Text = "自动保存间隔时间：";
            lblInterval.Location = new Point(16, 84);
            lblInterval.AutoSize = true;

            _numInterval = new NumericUpDown();
            _numInterval.Minimum = 1;
            _numInterval.Maximum = 120;
            _numInterval.Location = new Point(142, 81);
            _numInterval.Width = 70;

            Label lblUnit = new Label();
            lblUnit.Text = "分钟（范围 1 - 120 分钟）";
            lblUnit.Location = new Point(220, 84);
            lblUnit.AutoSize = true;

            grpCore.Controls.Add(_chkAutoStart);
            grpCore.Controls.Add(_chkEnabled);
            grpCore.Controls.Add(lblInterval);
            grpCore.Controls.Add(_numInterval);
            grpCore.Controls.Add(lblUnit);
            this.Controls.Add(grpCore);

            y += 128;

            GroupBox grpSafe = new GroupBox();
            grpSafe.Text = "安全与备份策略";
            grpSafe.Location = new Point(14, y);
            grpSafe.Size = new Size(462, 198);

            _chkBackupUntitled = new CheckBox();
            _chkBackupUntitled.Text = "自动备份尚未命名的地图（静默存到备份目录，不弹另存为窗口）";
            _chkBackupUntitled.Location = new Point(16, 24);
            _chkBackupUntitled.AutoSize = true;

            _chkRollingBackup = new CheckBox();
            _chkRollingBackup.Text = "保存 MXD 时同时保留历史备份副本（防止崩溃损坏原文件）";
            _chkRollingBackup.Location = new Point(16, 52);
            _chkRollingBackup.AutoSize = true;

            Label lblMaxBackup = new Label();
            lblMaxBackup.Text = "每个地图最多保留备份份数：";
            lblMaxBackup.Location = new Point(36, 82);
            lblMaxBackup.AutoSize = true;

            _numMaxBackups = new NumericUpDown();
            _numMaxBackups.Minimum = 1;
            _numMaxBackups.Maximum = 30;
            _numMaxBackups.Location = new Point(214, 79);
            _numMaxBackups.Width = 60;

            _chkSaveEdits = new CheckBox();
            _chkSaveEdits.Text = "编辑会话中同时保存要素修改（注意：保存编辑会清空撤销记录）";
            _chkSaveEdits.Location = new Point(16, 110);
            _chkSaveEdits.AutoSize = true;

            _chkStatusBar = new CheckBox();
            _chkStatusBar.Text = "每次自动保存后在左下角状态栏静默提示";
            _chkStatusBar.Location = new Point(16, 136);
            _chkStatusBar.AutoSize = true;

            Label lblFolder = new Label();
            lblFolder.Text = "备份目录：";
            lblFolder.Location = new Point(16, 166);
            lblFolder.AutoSize = true;

            _txtBackupFolder = new TextBox();
            _txtBackupFolder.Location = new Point(84, 163);
            _txtBackupFolder.Width = 292;

            _btnBrowseFolder = new Button();
            _btnBrowseFolder.Text = "浏览...";
            _btnBrowseFolder.Location = new Point(382, 161);
            _btnBrowseFolder.Size = new Size(66, 26);
            _btnBrowseFolder.Click += OnBrowseFolderClick;

            grpSafe.Controls.Add(_chkBackupUntitled);
            grpSafe.Controls.Add(_chkRollingBackup);
            grpSafe.Controls.Add(lblMaxBackup);
            grpSafe.Controls.Add(_numMaxBackups);
            grpSafe.Controls.Add(_chkSaveEdits);
            grpSafe.Controls.Add(_chkStatusBar);
            grpSafe.Controls.Add(lblFolder);
            grpSafe.Controls.Add(_txtBackupFolder);
            grpSafe.Controls.Add(_btnBrowseFolder);
            this.Controls.Add(grpSafe);

            y += 208;

            GroupBox grpStatus = new GroupBox();
            grpStatus.Text = "当前运行状态";
            grpStatus.Location = new Point(14, y);
            grpStatus.Size = new Size(462, 100);

            _lblStatusSummary = new Label();
            _lblStatusSummary.Location = new Point(16, 22);
            _lblStatusSummary.Size = new Size(432, 70);
            grpStatus.Controls.Add(_lblStatusSummary);
            this.Controls.Add(grpStatus);

            y += 110;

            _btnOpenBackup = new Button();
            _btnOpenBackup.Text = "打开备份文件夹";
            _btnOpenBackup.Location = new Point(14, y);
            _btnOpenBackup.Size = new Size(112, 28);
            _btnOpenBackup.Click += OnOpenBackupClick;

            _btnOpenLog = new Button();
            _btnOpenLog.Text = "查看运行日志";
            _btnOpenLog.Location = new Point(134, y);
            _btnOpenLog.Size = new Size(102, 28);
            _btnOpenLog.Click += OnOpenLogClick;

            _btnOk = new Button();
            _btnOk.Text = "保存设置";
            _btnOk.Location = new Point(296, y);
            _btnOk.Size = new Size(86, 28);
            _btnOk.Click += OnOkClick;

            _btnCancel = new Button();
            _btnCancel.Text = "取消";
            _btnCancel.Location = new Point(390, y);
            _btnCancel.Size = new Size(86, 28);
            _btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(_btnOpenBackup);
            this.Controls.Add(_btnOpenLog);
            this.Controls.Add(_btnOk);
            this.Controls.Add(_btnCancel);

            this.AcceptButton = _btnOk;
            this.CancelButton = _btnCancel;
        }

        private void LoadCurrentValues()
        {
            AutoSaveManager mgr = AutoSaveManager.Instance;
            AutoSaveConfig cfg = mgr.Config;

            _chkAutoStart.Checked = cfg.AutoStartOnLaunch;
            _chkEnabled.Checked = cfg.Enabled;
            _numInterval.Value = Math.Max(_numInterval.Minimum, Math.Min(_numInterval.Maximum, cfg.IntervalMinutes));
            _chkBackupUntitled.Checked = cfg.BackupUntitledDocument;
            _chkRollingBackup.Checked = cfg.EnableRollingBackup;
            _numMaxBackups.Value = Math.Max(_numMaxBackups.Minimum, Math.Min(_numMaxBackups.Maximum, cfg.MaxBackupFiles));
            _chkSaveEdits.Checked = cfg.SaveEditsInSession;
            _chkStatusBar.Checked = cfg.ShowStatusBarMessage;
            _txtBackupFolder.Text = cfg.BackupFolder;

            string docPath = mgr.GetCurrentDocumentPath();
            string docText = string.IsNullOrEmpty(docPath) ? "（未命名地图）" : docPath;
            string lastTimeText = mgr.LastSaveTime.HasValue ? mgr.LastSaveTime.Value.ToString("HH:mm:ss") : "尚未触发";
            string nextTimeText = mgr.IsRunning ? mgr.NextSaveTime.ToString("HH:mm:ss") : "已暂停";

            _lblStatusSummary.Text = string.Format(
                "当前地图：{0}\r\n上次保存：{1}    下次预计：{2}    本次累计：{3} 次\r\n状态说明：{4}",
                docText, lastTimeText, nextTimeText, mgr.SaveCount, mgr.LastStatusMessage);
        }

        private void OnBrowseFolderClick(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dlg = new FolderBrowserDialog())
            {
                dlg.Description = "选择自动保存备份目录";
                if (Directory.Exists(_txtBackupFolder.Text))
                {
                    dlg.SelectedPath = _txtBackupFolder.Text;
                }
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _txtBackupFolder.Text = dlg.SelectedPath;
                }
            }
        }

        private void OnOpenBackupClick(object sender, EventArgs e)
        {
            try
            {
                string folder = _txtBackupFolder.Text.Trim();
                if (string.IsNullOrWhiteSpace(folder))
                {
                    folder = AutoSaveConfig.GetDefaultBackupFolder();
                }
                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }
                Process.Start("explorer.exe", folder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "无法打开备份目录：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnOpenLogClick(object sender, EventArgs e)
        {
            try
            {
                string logPath = AutoSaveConfig.GetLogFilePath();
                if (!File.Exists(logPath))
                {
                    AutoSaveLogger.Log("日志已初始化");
                }
                Process.Start("notepad.exe", logPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "无法打开日志文件：" + ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnOkClick(object sender, EventArgs e)
        {
            AutoSaveConfig updated = new AutoSaveConfig();
            updated.AutoStartOnLaunch = _chkAutoStart.Checked;
            updated.Enabled = _chkEnabled.Checked;
            updated.IntervalMinutes = (int)_numInterval.Value;
            updated.BackupUntitledDocument = _chkBackupUntitled.Checked;
            updated.EnableRollingBackup = _chkRollingBackup.Checked;
            updated.MaxBackupFiles = (int)_numMaxBackups.Value;
            updated.SaveEditsInSession = _chkSaveEdits.Checked;
            updated.ShowStatusBarMessage = _chkStatusBar.Checked;
            updated.BackupFolder = _txtBackupFolder.Text.Trim();

            AutoSaveManager.Instance.ApplyConfig(updated);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
