using ClipNest.Classes_Services;
using Microsoft.Win32;
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using Task = System.Threading.Tasks.Task; // Add this alias to resolve ambiguity

namespace ClipNest.Forms
{
    public partial class SettingsForm : Form
    {
        // Add this at the beginning of the SettingsForm class
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }

        // Public properties to expose settings to main form
        public bool EnableImageCapture { get; private set; }
        public bool IgnoreCopiedPasswords { get; private set; }
        public bool EnableHistoryExport { get; private set; }
        public int MaxHistoryCount { get; private set; }
        public bool EnableTagging => chkEnableTagging.Checked;
        public bool ClipboardPaused => chkPauseClipboard.Checked;
        public string DefaultExportPath => txtDefaultExportFolder.Text;

        // Event to notify main form when settings change
        public event System.Action SettingsChanged;

        // ques
        private Image _quesLightmode;
        private Image _quesDarkmode;

        public SettingsForm()
        {
            InitializeComponent();

            _quesLightmode = Properties.Resources.que;
            _quesDarkmode = Properties.Resources.qu;

            // Enable double buffering for the SettingsForm itself
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();
        }

        // Helper method to set DoubleBuffered property using reflection
        private static void SetDoubleBuffered(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            tooltipHelper = new ToolTip();
            tooltipHelper.IsBalloon = true;
            tooltipHelper.ShowAlways = true;
            tooltipHelper.UseAnimation = true;
            tooltipHelper.UseFading = true;
            tooltipHelper.AutoPopDelay = 10000;
            tooltipHelper.InitialDelay = 500;
            tooltipHelper.ReshowDelay = 100;
            tooltipHelper.ToolTipTitle = "ClipNest Tip";
            tooltipHelper.ToolTipIcon = ToolTipIcon.Info;
            tooltipHelper.BackColor = Color.FromArgb(245, 250, 255); // subtle light tone
            tooltipHelper.ForeColor = Color.FromArgb(50, 50, 50);    // dark readable text


            ApplyThemeToSettingsForm();

            // Load current settings
            chkEnableImage.Checked = Properties.Settings.Default.EnableImageCapture;
            chkIgnorePasswords.Checked = Properties.Settings.Default.IgnoreCopiedPasswords;
            chkEnableExport.Checked = Properties.Settings.Default.EnableHistoryExport;
            chkEnableTagging.Checked = Properties.Settings.Default.EnableTagging;
            chkPauseClipboard.Checked = Properties.Settings.Default.ClipboardPaused;
            chkDarkTheme.Checked = Properties.Settings.Default.DarkThemeEnabled;
            // Load current startup setting
            chkStartWithWindows.Checked = Properties.Settings.Default.StartWithWindows;

            // Select current max history count

            int maxCount = Properties.Settings.Default.MaxHistoryCount;
            if (maxCount <= 0) maxCount = 25;
            cmbMaxHistory.SelectedItem = maxCount.ToString();
            tooltipHelper.SetToolTip(PicNotice,
                                             $"When You’ve reached your clipboard limit of {maxCount} items.\n" +
                                              "Old (non-pinned) items will be deleted when new items are copied.\n" +
                                              "Increase this limit in here.");

            tooltipHelper.SetToolTip(chkPauseClipboard,
                                              "When enabled, ClipNest will stop monitoring new clipboard activity.\n" +
                                              "Use this when you want to temporarily disable clipboard tracking.");

            tooltipHelper.SetToolTip(chkEnableImage,
                                              "When enabled, ClipNest also copies Images onto clipboard .\n" +
                                              "Use this when you want to Copy Images as well.");

            // Set default export path
            txtDefaultExportFolder.Text = !string.IsNullOrEmpty(Properties.Settings.Default.DefaultExportPath)
                ? Properties.Settings.Default.DefaultExportPath
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ClipNest");

        }

        private async void btnSaveSettings_Click(object sender, EventArgs e)
        {



            // Validate max history count
            if (!int.TryParse(cmbMaxHistory.SelectedItem?.ToString(), out int maxCount) || maxCount <= 0)
            {
                MessageBox.Show("Please select a valid maximum history count.", "Invalid Setting",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate export path if export is enabled
            if (chkEnableExport.Checked && !Directory.Exists(txtDefaultExportFolder.Text))
            {
                var result = MessageBox.Show("The export folder doesn't exist. Create it?", "Folder Not Found",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        Directory.CreateDirectory(txtDefaultExportFolder.Text);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to create folder: {ex.Message}", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
                else
                {
                    return;
                }
            }

            // Save settings
            bool darkThemeChanged = Properties.Settings.Default.DarkThemeEnabled != chkDarkTheme.Checked;
            Properties.Settings.Default.EnableImageCapture = chkEnableImage.Checked;
            Properties.Settings.Default.IgnoreCopiedPasswords = chkIgnorePasswords.Checked;
            Properties.Settings.Default.EnableHistoryExport = chkEnableExport.Checked;
            Properties.Settings.Default.EnableTagging = chkEnableTagging.Checked;
            Properties.Settings.Default.ClipboardPaused = chkPauseClipboard.Checked;
            Properties.Settings.Default.MaxHistoryCount = maxCount;
            Properties.Settings.Default.DefaultExportPath = txtDefaultExportFolder.Text;
            Properties.Settings.Default.DarkThemeEnabled = chkDarkTheme.Checked;

            // Save settings
            bool startWithWindowsChanged = Properties.Settings.Default.StartWithWindows != chkStartWithWindows.Checked;
            Properties.Settings.Default.StartWithWindows = chkStartWithWindows.Checked;

            if (startWithWindowsChanged)
            {
                SetStartup(chkStartWithWindows.Checked);
            }

            // Update public properties
            EnableImageCapture = chkEnableImage.Checked;
            IgnoreCopiedPasswords = chkIgnorePasswords.Checked;
            EnableHistoryExport = chkEnableExport.Checked;
            MaxHistoryCount = maxCount;

            // Create a proper loading form with double buffering
            var loadingForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,
                Size = new Size(100, 100),
                ShowInTaskbar = false,
                BackColor = Color.Black,
                TransparencyKey = Color.Magenta, // For smooth edges if using PNG
                Opacity = 0.9
            };

            // Enable double buffering for the loading form
            typeof(Form).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, loadingForm, new object[] { true });

            // Replace the problematic spinner initialization block in btnSaveSettings_Click with the following:

            // Create an animated GIF control
            var spinner = new PictureBox
            {
                Size = new Size(500, 500),
                Location = new Point(
                    19, 2
                ),
                Dock = DockStyle.None,
                Image = Properties.Resources.lol, // Make sure this is an animated GIF
                BackColor = Color.Transparent
            };

            loadingForm.Controls.Add(spinner);

            // Show the form before starting the operation
            loadingForm.Show(this);
            loadingForm.BringToFront();
            Application.DoEvents(); // Force immediate display

            try
            {
                await Task.Run(() =>
                {
                    // Your save operation code...
                    this.Invoke(new System.Action(() =>
                    {
                        Properties.Settings.Default.Save();
                        SettingsChanged?.Invoke();
                        MessageBox.Show("Settings saved successfully!", "ClipNest",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }));
                });
            }
            finally
            {
                // Fade out the loading form
                for (int i = 10; i >= 0; i--)
                {
                    loadingForm.Opacity = i * 0.1;
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(20);
                }
                loadingForm.Close();
                loadingForm.Dispose();
            }


        }

        // In SettingsForm.cs
        public void ResetToSavedSettings()
        {
            // This will reload all settings from Properties.Settings.Default
            chkEnableImage.Checked = Properties.Settings.Default.EnableImageCapture;
            chkIgnorePasswords.Checked = Properties.Settings.Default.IgnoreCopiedPasswords;
            chkEnableExport.Checked = Properties.Settings.Default.EnableHistoryExport;
            chkEnableTagging.Checked = Properties.Settings.Default.EnableTagging;
            chkPauseClipboard.Checked = Properties.Settings.Default.ClipboardPaused;
            chkDarkTheme.Checked = Properties.Settings.Default.DarkThemeEnabled;
            chkStartWithWindows.Checked = Properties.Settings.Default.StartWithWindows;

            int maxCount = Properties.Settings.Default.MaxHistoryCount;
            if (maxCount <= 0) maxCount = 25;
            cmbMaxHistory.SelectedItem = maxCount.ToString();

            txtDefaultExportFolder.Text = !string.IsNullOrEmpty(Properties.Settings.Default.DefaultExportPath)
                ? Properties.Settings.Default.DefaultExportPath
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ClipNest");
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowseExportFolder_Click(object sender, EventArgs e)
        {

            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Select a default folder to save clipboard history.";
                fbd.SelectedPath = txtDefaultExportFolder.Text;

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtDefaultExportFolder.Text = fbd.SelectedPath;
                }
            }

        }

        public void ApplyThemeToSettingsForm()
        {
            if (Properties.Settings.Default.DarkThemeEnabled)
            {
                ThemeManager.SetDarkTheme();
                PicNotice.Image = _quesDarkmode; // Set dark mode icon
                tooltipHelper.BackColor = ThemeManager.ToolTip;
                tooltipHelper.ForeColor = Color.WhiteSmoke;
            }
            else
            {
                ThemeManager.SetLightTheme();
                PicNotice.Image = _quesLightmode; // Set light mode icon
                tooltipHelper.BackColor = ThemeManager.ToolTip;
                tooltipHelper.ForeColor = Color.FromArgb(50, 50, 50);
            }

            // Apply to form
            this.BackColor = ThemeManager.SettingsForm;

            // Apply to panels
            panel1.BackColor = ThemeManager.SettingsPanel;
            panel2.BackColor = ThemeManager.SettingsPanel;
            panel3.BackColor = ThemeManager.SettingsPanel;

            // Apply to controls
            txtDefaultExportFolder.BackColor = ThemeManager.SettingsTextBox;
            btnBrowseExportFolder.BackColor = ThemeManager.SettingsBrowseButton;
            btnSaveSettings.BackColor = ThemeManager.SettingsSaveButton;

            // Apply text colors
            Color textColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;
            label1.ForeColor = textColor;
            label2.ForeColor = textColor;
            label3.ForeColor = textColor;
            label4.ForeColor = textColor;
            label5.ForeColor = textColor;
            chkEnableImage.ForeColor = textColor;
            chkIgnorePasswords.ForeColor = textColor;
            chkEnableExport.ForeColor = textColor;
            chkEnableTagging.ForeColor = textColor;
            chkPauseClipboard.ForeColor = textColor;
            chkDarkTheme.ForeColor = textColor;
            chkStartWithWindows.ForeColor = textColor;
        }

        private void chkEnableImage_CheckedChanged(object sender, EventArgs e)
        {

        }

        private async void chkDarkTheme_CheckedChanged(object sender, EventArgs e)
        {

            if (this.InvokeRequired)
            {
                this.Invoke(new System.Action(() => chkDarkTheme_CheckedChanged(sender, e)));
                return;
            }

            // Show loading indicator
            var loadingForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.CenterScreen,  // Changed to CenterParent
                Size = new Size(100, 100),
                ShowInTaskbar = false,
                TopMost = true,
                BackColor = Color.FromArgb(45, 45, 45),  // Darker background

                TransparencyKey = Color.Magenta,  // For transparent PNGs
                Opacity = 0  // Start transparent for fade-in
            };

            // Enable double buffering to prevent flickering
            typeof(Form).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, loadingForm, new object[] { true });

            var spinner = new PictureBox
            {
                Size = new Size(500, 500),
                Location = new Point(
                    19, 2
                ),
                Dock = DockStyle.None,
                BackColor = Color.Transparent,
                Image = Properties.Resources.lol  // Ensure this is an animated GIF
            };

            // Add fade-in animation
            // Use fully qualified name to resolve ambiguity and avoid variable shadowing
            var fadeTimer = new System.Windows.Forms.Timer { Interval = 20 };
            fadeTimer.Tick += (senderTimer, eventArgsTimer) =>
            {
                if (loadingForm.Opacity < 0.9)
                    loadingForm.Opacity += 0.1;
                else
                    fadeTimer.Stop();
            };
            {
                if (loadingForm.Opacity < 0.9)
                    loadingForm.Opacity += 0.1;
                else
                    fadeTimer.Stop();
            }
            ;

            loadingForm.Controls.Add(spinner);
            loadingForm.Show(this);
            fadeTimer.Start();

            try
            {
                // Make sure the animation starts before heavy work begins
                Application.DoEvents();

                await Task.Run(() =>
                {
                    // Apply theme changes on a background thread
                    this.Invoke(new System.Action(() =>
                    {
                        ApplyThemeToSettingsForm();
                        SettingsChanged?.Invoke();
                    }));
                });
            }
            finally
            {
                // Fade out before closing
                for (float opacity = 0.9f; opacity > 0; opacity -= 0.1f)
                {
                    if (loadingForm.IsDisposed) break;
                    loadingForm.Opacity = opacity;
                    Application.DoEvents();
                    Thread.Sleep(20);
                }

                if (!loadingForm.IsDisposed)
                {
                    loadingForm.Close();
                    loadingForm.Dispose();
                }
            }

        }

        private void SetStartup(bool enable)
        {
            try
            {
                using (RegistryKey rk = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (enable)
                    {
                        rk.SetValue("ClipNest", "\"" + Application.ExecutablePath + "\"");
                    }
                    else
                    {
                        rk.DeleteValue("ClipNest", false);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update startup settings: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SettingsForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                ResetToSavedSettings();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void PicNotice_Click(object sender, EventArgs e)
        {

        }
    }
}
