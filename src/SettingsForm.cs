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
        private NumericUpDown _numHours;
        private NumericUpDown _numMinutes;
        private NumericUpDown _numSeconds;
        private Label _lblIntervalHint;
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
            this.Text = "ArcGIS 10.8 自动保存设置 (v1.1)";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(510, 560);
            this.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Regular);

            int y = 14;

            GroupBox grpCore = new GroupBox();
            grpCore.Text = "基本自动保存与自由间隔设置";
            grpCore.Location = new Point(14, y);
            grpCore.Size = new Size(482, 180);

            _chkAutoStart = new CheckBox();
            _chkAutoStart.Text = "打开 ArcMap 时自动加载并开启自动保存（推荐）";
            _chkAutoStart.Location = new Point(16, 24);
            _chkAutoStart.AutoSize = true;

            _chkEnabled = new CheckBox();
            _chkEnabled.Text = "当前启用自动定时保存";
            _chkEnabled.Location = new Point(16, 50);
            _chkEnabled.AutoSize = true;

            Label lblInterval = new Label();
            lblInterval.Text = "自定义间隔：";
            lblInterval.Location = new Point(16, 84);
            lblInterval.AutoSize = true;

            _numHours = new NumericUpDown();
            _numHours.Minimum = 0;
            _numHours.Maximum = 24;
            _numHours.Location = new Point(102, 81);
            _numHours.Width = 54;
            _numHours.ValueChanged += OnTimePartChanged;

            Label lblH = new Label();
            lblH.Text = "小时";
            lblH.Location = new Point(160, 84);
            lblH.AutoSize = true;

            _numMinutes = new NumericUpDown();
            _numMinutes.Minimum = 0;
            _numMinutes.Maximum = 59;
            _numMinutes.Location = new Point(196, 81);
            _numMinutes.Width = 54;
            _numMinutes.ValueChanged += OnTimePartChanged;

            Label lblM = new Label();
            lblM.Text = "分";
            lblM.Location = new Point(254, 84);
            lblM.AutoSize = true;

            _numSeconds = new NumericUpDown();
            _numSeconds.Minimum = 0;
            _numSeconds.Maximum = 59;
            _numSeconds.Location = new Point(278, 81);
            _numSeconds.Width = 54;
            _numSeconds.ValueChanged += OnTimePartChanged;

            Label lblS = new Label();
            lblS.Text = "秒（最小 1 秒）";
            lblS.Location = new Point(336, 84);
            lblS.AutoSize = true;

            Label lblQuick = new Label();
            lblQuick.Text = "快捷填入：";
            lblQuick.Location = new Point(16, 118);
            lblQuick.AutoSize = true;

            int bx = 90;
            int[] quickSecs = new int[] { 5, 10, 30, 60, 180, 300, 600 };
            string[] quickTexts = new string[] { "5秒", "10秒", "30秒", "1分", "3分", "5分", "10分" };
            for (int i = 0; i < quickSecs.Length; i++)
            {
                int secValue = quickSecs[i];
                Button btnQ = new Button();
                btnQ.Text = quickTexts[i];
                btnQ.Location = new Point(bx, 113);
                btnQ.Size = new Size(50, 24);
                btnQ.Click += delegate { SetTimeBoxes(secValue); };
                grpCore.Controls.Add(btnQ);
                bx += 54;
            }

            _lblIntervalHint = new Label();
            _lblIntervalHint.Location = new Point(16, 148);
            _lblIntervalHint.Size = new Size(450, 22);
            _lblIntervalHint.ForeColor = Color.FromArgb(71, 85, 105);

            grpCore.Controls.Add(_chkAutoStart);
            grpCore.Controls.Add(_chkEnabled);
            grpCore.Controls.Add(lblInterval);
            grpCore.Controls.Add(_numHours);
            grpCore.Controls.Add(lblH);
            grpCore.Controls.Add(_numMinutes);
            grpCore.Controls.Add(lblM);
            grpCore.Controls.Add(_numSeconds);
            grpCore.Controls.Add(lblS);
            grpCore.Controls.Add(lblQuick);
            grpCore.Controls.Add(_lblIntervalHint);
            this.Controls.Add(grpCore);

            y += 190;

            GroupBox grpSafe = new GroupBox();
            grpSafe.Text = "安全与备份策略";
            grpSafe.Location = new Point(14, y);
            grpSafe.Size = new Size(482, 198);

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
            _txtBackupFolder.Width = 312;

            _btnBrowseFolder = new Button();
            _btnBrowseFolder.Text = "浏览...";
            _btnBrowseFolder.Location = new Point(402, 161);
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
            grpStatus.Size = new Size(482, 100);

            _lblStatusSummary = new Label();
            _lblStatusSummary.Location = new Point(16, 22);
            _lblStatusSummary.Size = new Size(452, 70);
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
            _btnOk.Location = new Point(316, y);
            _btnOk.Size = new Size(86, 28);
            _btnOk.Click += OnOkClick;

            _btnCancel = new Button();
            _btnCancel.Text = "取消";
            _btnCancel.Location = new Point(410, y);
            _btnCancel.Size = new Size(86, 28);
            _btnCancel.DialogResult = DialogResult.Cancel;

            this.Controls.Add(_btnOpenBackup);
            this.Controls.Add(_btnOpenLog);
            this.Controls.Add(_btnOk);
            this.Controls.Add(_btnCancel);

            this.AcceptButton = _btnOk;
            this.CancelButton = _btnCancel;
        }

        private void SetTimeBoxes(int totalSeconds)
        {
            if (totalSeconds < AutoSaveConfig.MinIntervalSeconds)
                totalSeconds = AutoSaveConfig.MinIntervalSeconds;
            if (totalSeconds > AutoSaveConfig.MaxIntervalSeconds)
                totalSeconds = AutoSaveConfig.MaxIntervalSeconds;

            int h = totalSeconds / 3600;
            int m = (totalSeconds % 3600) / 60;
            int s = totalSeconds % 60;

            _numHours.Value = Math.Min(_numHours.Maximum, h);
            _numMinutes.Value = Math.Min(_numMinutes.Maximum, m);
            _numSeconds.Value = Math.Min(_numSeconds.Maximum, s);
            UpdateIntervalHint();
        }

        private int GetSelectedTotalSeconds()
        {
            return (int)_numHours.Value * 3600 + (int)_numMinutes.Value * 60 + (int)_numSeconds.Value;
        }

        private void OnTimePartChanged(object sender, EventArgs e)
        {
            UpdateIntervalHint();
        }

        private void UpdateIntervalHint()
        {
            int total = GetSelectedTotalSeconds();
            if (total <= 0)
            {
                _lblIntervalHint.ForeColor = Color.Crimson;
                _lblIntervalHint.Text = "请设置至少 1 秒的保存间隔";
            }
            else if (total < 10)
            {
                _lblIntervalHint.ForeColor = Color.DarkOrange;
                _lblIntervalHint.Text = string.Format("当前总间隔：{0}（提示：大地图高频保存可能轻微卡顿，可随时调整）",
                    AutoSaveConfig.FormatInterval(total));
            }
            else
            {
                _lblIntervalHint.ForeColor = Color.FromArgb(71, 85, 105);
                _lblIntervalHint.Text = string.Format("当前总间隔：{0}（工具条输入框也可直接打字如 15秒、1分30秒 回车）",
                    AutoSaveConfig.FormatInterval(total));
            }
        }

        private void LoadCurrentValues()
        {
            AutoSaveManager mgr = AutoSaveManager.Instance;
            AutoSaveConfig cfg = mgr.Config;

            _chkAutoStart.Checked = cfg.AutoStartOnLaunch;
            _chkEnabled.Checked = cfg.Enabled;
            SetTimeBoxes(cfg.IntervalSeconds);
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
            int totalSeconds = GetSelectedTotalSeconds();
            if (totalSeconds < AutoSaveConfig.MinIntervalSeconds)
            {
                MessageBox.Show(this, "自动保存间隔不能小于 1 秒，请重新输入。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (totalSeconds > AutoSaveConfig.MaxIntervalSeconds)
            {
                MessageBox.Show(this, "自动保存间隔不能超过 24 小时，请重新输入。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            AutoSaveConfig updated = new AutoSaveConfig();
            updated.AutoStartOnLaunch = _chkAutoStart.Checked;
            updated.Enabled = _chkEnabled.Checked;
            updated.IntervalSeconds = totalSeconds;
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
