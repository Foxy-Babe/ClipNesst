using ClipNest.Classes_Services;
using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClipNest.Forms
{
    public partial class MainForm : Form
    {
        private readonly DatabaseService _dbService;
        private bool isSidebarExpanded = true;
        private int sidebarMaxWidth = 127;
        private int sidebarMinWidth = 50;

        // Keep track of the currently loaded form instance
        private Form currentLoadedForm = null;
        private Form activeForm = null;

        private bool _isFormLoading = false;

        private ClipForm _clipFormInstance;
        private SettingsForm _settingsFormInstance;

        private Image _hideSidebarImage;
        private Image _showSidebarImage;

        private Image _hideSidebarImageLightMode;
        private Image _showSidebarImageLightMode;
        private Image _settingsImageLightMode;
        private Image _clipboardImageLightMode;


        // Add these fields to store dark mode images
        private Image _hideSidebarImageDarkMode;
        private Image _showSidebarImageDarkMode;
        private Image _settingsImageDarkMode;
        private Image _clipboardImageDarkMode;

        public MainForm()
        {
            // Start with opacity 0 before the form is shown
            this.Opacity = 0;

            // Add this before InitializeComponent()
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.DoubleBuffer, true);
            this.DoubleBuffered = true;
            InitializeComponent();

            _dbService = new DatabaseService();

            UpdateSidebarButtonAppearance();

            // --- ADD THIS LOADING LOGIC TO YOUR CONSTRUCTOR ---
            _clipFormInstance = new ClipForm();
            _settingsFormInstance = new SettingsForm();
            _clipFormInstance.LoadHistoryFromDatabase(); // Do the heavy loading here!
                                                         // ----------------------------------------------------

            // Load theme images once
            _hideSidebarImageLightMode = ClipNest.Properties.Resources.clo;
            _showSidebarImageLightMode = ClipNest.Properties.Resources.ope;
            _settingsImageLightMode = ClipNest.Properties.Resources.set;
            _clipboardImageLightMode = ClipNest.Properties.Resources.cli;
            _hideSidebarImageDarkMode = ClipNest.Properties.Resources.close;
            _showSidebarImageDarkMode = ClipNest.Properties.Resources.open;
            _settingsImageDarkMode = ClipNest.Properties.Resources.settings;
            _clipboardImageDarkMode = ClipNest.Properties.Resources.clip;
            _hideSidebarImage = ClipNest.Properties.Resources.clo; // Assuming you have an image resource for hiding sidebar
            _showSidebarImage = ClipNest.Properties.Resources.ope;


            _clipFormInstance = new ClipForm();
            _settingsFormInstance = new SettingsForm();

            ApplyThemeToMainForm(); // Add this



            // Update the SettingsChanged event handler
            _settingsFormInstance.SettingsChanged += () =>
            {
                _clipFormInstance.OnSettingsChanged();
                ApplyThemeToMainForm();
            };

            // Attach the Resize event to update the layout immediately if needed
            this.Resize += new EventHandler(MainForm_Resize);

            // Enable double buffering for the MainForm itself
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            this.UpdateStyles();

            // Enable double buffering
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            EnableDoubleBuffering(pnlShow);
            this.UpdateStyles();
            UpdatePanelStyles(pnlShow);
        }

        private void UpdateSidebarButtonAppearance()
        {
            if (btnSidebar == null) return;

            if (isSidebarExpanded)
            {
                if (_hideSidebarImage != null) btnSidebar.Image = _hideSidebarImage;

            }
            else
            {
                if (_showSidebarImage != null) btnSidebar.Image = _showSidebarImage;

            }
        }

        private void ApplyThemeToMainForm()
        {
            if (Properties.Settings.Default.DarkThemeEnabled)
            {
                ThemeManager.SetDarkTheme();
                _hideSidebarImage = _hideSidebarImageDarkMode;
                _showSidebarImage = _showSidebarImageDarkMode;
                btnSettings.Image = _settingsImageDarkMode;
                btnClipBoard.Image = _clipboardImageDarkMode;

            }
            else
            {
                ThemeManager.SetLightTheme();
                _hideSidebarImage = _hideSidebarImageLightMode;
                _showSidebarImage = _showSidebarImageLightMode;
                btnSettings.Image = _settingsImageLightMode;
                btnClipBoard.Image = _clipboardImageLightMode;
            }
            UpdateSidebarButtonAppearance();

            // Apply to main form
            this.BackColor = ThemeManager.FormBackground;
            PnlSidebar.BackColor = ThemeManager.Sidebar;
            //pnlShow.BackColor = ThemeManager.pnlShow;

            // Apply to navigation buttons
            btnSidebar.FlatAppearance.BorderColor = ThemeManager.NavButtonsBorderColor; // Apply border color

            btnClipBoard.BackColor = ThemeManager.NavButtons;
            btnClipBoard.FlatAppearance.BorderColor = ThemeManager.NavButtonsBorderColor; // Apply border color

            btnSettings.BackColor = ThemeManager.NavButtons;
            btnSettings.FlatAppearance.BorderColor = ThemeManager.NavButtonsBorderColor; // Apply border color

            btnClipBoard.ForeColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;
            btnSettings.ForeColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;

            // Force apply themes to child forms
            _clipFormInstance?.OnSettingsChanged();
            _settingsFormInstance?.ApplyThemeToSettingsForm();
        }

        private void EnableDoubleBuffering(Control control)
        {
            // Use reflection to access the protected SetStyle method
            MethodInfo setStyleMethod = typeof(Control).GetMethod("SetStyle", BindingFlags.Instance | BindingFlags.NonPublic);
            if (setStyleMethod != null)
            {
                setStyleMethod.Invoke(control, new object[] { ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true });
            }
        }

        private void UpdatePanelStyles(Panel panel)
        {
            // Use reflection to access the protected UpdateStyles method
            MethodInfo updateStylesMethod = typeof(Control).GetMethod("UpdateStyles", BindingFlags.Instance | BindingFlags.NonPublic);
            if (updateStylesMethod != null)
            {
                updateStylesMethod.Invoke(panel, null);
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            // Show a loading state first
            this.SuspendLayout();

            // Immediately show the clipboard form with a loading state
            SwitchToForm(_clipFormInstance);

            // Asynchronously load the heavy content
            await Task.Run(() =>
            {
                // Get the data in background
                var items = _dbService.GetAllItems();

                // Then update UI on UI thread
                this.Invoke(new Action(() =>
                {
                    _clipFormInstance.SetClipboardItems(items);
                    _clipFormInstance.LoadHistoryFromDatabase();

                    // Fade in the form when done
                    for (int i = 0; i <= 10; i++)
                    {
                        this.Opacity = i * 0.1;
                        Application.DoEvents();
                        System.Threading.Thread.Sleep(30);
                    }
                    this.Opacity = 1;
                    this.ResumeLayout(true);
                }));
            });
        }

        // Add this to your MainForm class





        private void btnClipBoard_Click(object sender, EventArgs e)
        {

            if (_clipFormInstance == null)
            {
                _clipFormInstance = new ClipForm();
                // Pre-load the form
                _clipFormInstance.LoadHistoryFromDatabase();
            }
            SwitchToForm(_clipFormInstance);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {

            if (_settingsFormInstance == null)
            {
                _settingsFormInstance = new SettingsForm();
            }
            // Reset settings form to saved values before showing
            _settingsFormInstance.ResetToSavedSettings();
            SwitchToForm(_settingsFormInstance);

        }

        // Add this method to handle form switching more smoothly
        // In MainForm.cs

        private void SwitchToForm(Form targetForm)
        {
            // If the target form is already displayed, do nothing.
            if (pnlShow.Controls.Count > 0 && pnlShow.Controls[0] == targetForm)
                return;

            EnableDoubleBuffering(targetForm);
            // Suspend layout to prevent flickering
            targetForm.SuspendLayout();
            pnlShow.SuspendLayout();

            // Clear the panel of any existing form
            pnlShow.Controls.Clear();

            // Configure and add the new form
            targetForm.TopLevel = false;
            targetForm.FormBorderStyle = FormBorderStyle.None;
            targetForm.Dock = DockStyle.None;
            pnlShow.Controls.Add(targetForm);
            targetForm.Show();
            CenterFormInPanel(targetForm, pnlShow);

            // Resume layout
            pnlShow.ResumeLayout();

        }



        // Add this helper method to MainForm
        private static void SetDoubleBuffered(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void btnSidebar_Click(object sender, EventArgs e)
        {
            sidebarTimer.Start();
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
            EnableDoubleBuffering(pnlShow);
            if (isSidebarExpanded)
            {
                PnlSidebar.Width -= 10;
                if (PnlSidebar.Width <= sidebarMinWidth)
                {
                    isSidebarExpanded = false;
                    sidebarTimer.Stop();
                    UpdateSidebarButtonAppearance();
                }
            }
            else
            {
                PnlSidebar.Width += 10;
                if (PnlSidebar.Width >= sidebarMaxWidth)
                {
                    isSidebarExpanded = true;
                    sidebarTimer.Stop();
                    UpdateSidebarButtonAppearance();
                }
            }

            btnSidebar.Left = PnlSidebar.Width - btnSidebar.Width - 5;

            // After sidebar animation, recenter the currently displayed form
            if (pnlShow.Controls.Count > 0)
            {
                CenterFormInPanel((Form)pnlShow.Controls[0], pnlShow);
            }
            // Optional: Add a slight shadow effect for coolness
            PnlSidebar.Invalidate();

        }

        private void CenterFormInPanel(Form formToCenter, Panel parentPanel)
        {
            if (formToCenter == null || parentPanel == null) return;

            // Calculate the new X position to center the form horizontally
            int x = (parentPanel.Width - formToCenter.Width) / 2;
            // Calculate the new Y position to center the form vertically
            int y = (parentPanel.Height - formToCenter.Height) / 2;

            formToCenter.Location = new Point(x, y);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (pnlShow.Controls.Count > 0)
            {
                CenterFormInPanel((Form)pnlShow.Controls[0], pnlShow);
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {


            if (this.WindowState == FormWindowState.Minimized)
            {
                ShowInTaskbar = false;
                Hide();
                if (trayIcon != null)
                {
                    trayIcon.ShowBalloonTip(1000, "ClipNest", "Minimized to tray", ToolTipIcon.Info);
                }
            }
            else if (this.WindowState == FormWindowState.Normal)
            {
                ShowInTaskbar = true;
                if (this.IsHandleCreated)
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        if (pnlShow.Controls.Count > 0 && pnlShow.Controls[0] is Form form)
                        {
                            form.Refresh();
                        }
                    });
                }
            }
        }

        private void trayIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            Show();
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
            BringToFront();

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void pnlShow_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MainForm_VisibleChanged(object sender, EventArgs e)
        {

        }

        // Add this public method to the MainForm class

    }
}
