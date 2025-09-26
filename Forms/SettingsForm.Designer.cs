namespace ClipNest.Forms
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtDefaultExportFolder = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.chkEnableTagging = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbMaxHistory = new System.Windows.Forms.ComboBox();
            this.chkIgnorePasswords = new System.Windows.Forms.CheckBox();
            this.chkEnableImage = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.chkDarkTheme = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkPauseClipboard = new System.Windows.Forms.CheckBox();
            this.chkEnableExport = new System.Windows.Forms.CheckBox();
            this.tooltipHelper = new System.Windows.Forms.ToolTip(this.components);
            this.btnBrowseExportFolder = new System.Windows.Forms.Button();
            this.PicNotice = new System.Windows.Forms.PictureBox();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.chkStartWithWindows = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicNotice)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnBrowseExportFolder);
            this.panel1.Controls.Add(this.txtDefaultExportFolder);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(775, 132);
            this.panel1.TabIndex = 14;
            // 
            // txtDefaultExportFolder
            // 
            this.txtDefaultExportFolder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDefaultExportFolder.Location = new System.Drawing.Point(157, 58);
            this.txtDefaultExportFolder.Name = "txtDefaultExportFolder";
            this.txtDefaultExportFolder.Size = new System.Drawing.Size(568, 22);
            this.txtDefaultExportFolder.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Default Folder :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(338, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 29);
            this.label1.TabIndex = 8;
            this.label1.Text = "Settings";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.PicNotice);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.chkEnableTagging);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.cmbMaxHistory);
            this.panel2.Controls.Add(this.chkIgnorePasswords);
            this.panel2.Controls.Add(this.chkEnableImage);
            this.panel2.Location = new System.Drawing.Point(12, 150);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(775, 180);
            this.panel2.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(338, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 29);
            this.label4.TabIndex = 18;
            this.label4.Text = "History Log";
            // 
            // chkEnableTagging
            // 
            this.chkEnableTagging.AutoSize = true;
            this.chkEnableTagging.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnableTagging.Location = new System.Drawing.Point(157, 109);
            this.chkEnableTagging.Name = "chkEnableTagging";
            this.chkEnableTagging.Size = new System.Drawing.Size(351, 24);
            this.chkEnableTagging.TabIndex = 17;
            this.chkEnableTagging.Text = "Enable category tags (URLs, emails, code)";
            this.chkEnableTagging.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(186, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "Max History Items :";
            // 
            // cmbMaxHistory
            // 
            this.cmbMaxHistory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMaxHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbMaxHistory.FormattingEnabled = true;
            this.cmbMaxHistory.Items.AddRange(new object[] {
            "25",
            "100",
            "200"});
            this.cmbMaxHistory.Location = new System.Drawing.Point(370, 141);
            this.cmbMaxHistory.Name = "cmbMaxHistory";
            this.cmbMaxHistory.Size = new System.Drawing.Size(206, 28);
            this.cmbMaxHistory.TabIndex = 15;
            // 
            // chkIgnorePasswords
            // 
            this.chkIgnorePasswords.AutoSize = true;
            this.chkIgnorePasswords.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIgnorePasswords.Location = new System.Drawing.Point(157, 79);
            this.chkIgnorePasswords.Name = "chkIgnorePasswords";
            this.chkIgnorePasswords.Size = new System.Drawing.Size(217, 24);
            this.chkIgnorePasswords.TabIndex = 14;
            this.chkIgnorePasswords.Text = "Ignore copied passwords";
            this.chkIgnorePasswords.UseVisualStyleBackColor = true;
            // 
            // chkEnableImage
            // 
            this.chkEnableImage.AutoSize = true;
            this.chkEnableImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnableImage.Location = new System.Drawing.Point(157, 49);
            this.chkEnableImage.Name = "chkEnableImage";
            this.chkEnableImage.Size = new System.Drawing.Size(266, 24);
            this.chkEnableImage.TabIndex = 13;
            this.chkEnableImage.Text = "Enable image clipboard support";
            this.chkEnableImage.UseVisualStyleBackColor = true;
            this.chkEnableImage.CheckedChanged += new System.EventHandler(this.chkEnableImage_CheckedChanged);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.chkStartWithWindows);
            this.panel3.Controls.Add(this.chkDarkTheme);
            this.panel3.Controls.Add(this.label5);
            this.panel3.Controls.Add(this.chkPauseClipboard);
            this.panel3.Controls.Add(this.chkEnableExport);
            this.panel3.Location = new System.Drawing.Point(12, 336);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(775, 145);
            this.panel3.TabIndex = 16;
            // 
            // chkDarkTheme
            // 
            this.chkDarkTheme.AutoSize = true;
            this.chkDarkTheme.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDarkTheme.Location = new System.Drawing.Point(157, 88);
            this.chkDarkTheme.Name = "chkDarkTheme";
            this.chkDarkTheme.Size = new System.Drawing.Size(179, 24);
            this.chkDarkTheme.TabIndex = 17;
            this.chkDarkTheme.Text = "Enable Dark Theme";
            this.chkDarkTheme.UseVisualStyleBackColor = true;
            this.chkDarkTheme.CheckedChanged += new System.EventHandler(this.chkDarkTheme_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(338, 1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(98, 25);
            this.label5.TabIndex = 16;
            this.label5.Text = "ClipBoard";
            // 
            // chkPauseClipboard
            // 
            this.chkPauseClipboard.AutoSize = true;
            this.chkPauseClipboard.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkPauseClipboard.Location = new System.Drawing.Point(157, 29);
            this.chkPauseClipboard.Name = "chkPauseClipboard";
            this.chkPauseClipboard.Size = new System.Drawing.Size(234, 24);
            this.chkPauseClipboard.TabIndex = 15;
            this.chkPauseClipboard.Text = "Pause clipboard monitoring";
            this.chkPauseClipboard.UseVisualStyleBackColor = true;
            // 
            // chkEnableExport
            // 
            this.chkEnableExport.AutoSize = true;
            this.chkEnableExport.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkEnableExport.Location = new System.Drawing.Point(157, 59);
            this.chkEnableExport.Name = "chkEnableExport";
            this.chkEnableExport.Size = new System.Drawing.Size(239, 24);
            this.chkEnableExport.TabIndex = 14;
            this.chkEnableExport.Text = "Enable export history button";
            this.chkEnableExport.UseVisualStyleBackColor = true;
            // 
            // btnBrowseExportFolder
            // 
            this.btnBrowseExportFolder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseExportFolder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseExportFolder.Location = new System.Drawing.Point(157, 86);
            this.btnBrowseExportFolder.Name = "btnBrowseExportFolder";
            this.btnBrowseExportFolder.Size = new System.Drawing.Size(103, 43);
            this.btnBrowseExportFolder.TabIndex = 11;
            this.btnBrowseExportFolder.Text = "Browse...";
            this.btnBrowseExportFolder.UseVisualStyleBackColor = true;
            this.btnBrowseExportFolder.Click += new System.EventHandler(this.btnBrowseExportFolder_Click);
            // 
            // PicNotice
            // 
            this.PicNotice.Image = global::ClipNest.Properties.Resources.que;
            this.PicNotice.Location = new System.Drawing.Point(157, 139);
            this.PicNotice.Name = "PicNotice";
            this.PicNotice.Size = new System.Drawing.Size(23, 22);
            this.PicNotice.TabIndex = 19;
            this.PicNotice.TabStop = false;
            this.PicNotice.Click += new System.EventHandler(this.PicNotice_Click);
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveSettings.Location = new System.Drawing.Point(331, 487);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(141, 39);
            this.btnSaveSettings.TabIndex = 3;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = true;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // chkStartWithWindows
            // 
            this.chkStartWithWindows.AutoSize = true;
            this.chkStartWithWindows.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStartWithWindows.Location = new System.Drawing.Point(157, 118);
            this.chkStartWithWindows.Name = "chkStartWithWindows";
            this.chkStartWithWindows.Size = new System.Drawing.Size(175, 24);
            this.chkStartWithWindows.TabIndex = 18;
            this.chkStartWithWindows.Text = "Start with Windows";
            this.chkStartWithWindows.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(796, 531);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnSaveSettings);
            this.Name = "SettingsForm";
            this.Text = "S";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.VisibleChanged += new System.EventHandler(this.SettingsForm_VisibleChanged);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicNotice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBrowseExportFolder;
        private System.Windows.Forms.TextBox txtDefaultExportFolder;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkEnableTagging;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbMaxHistory;
        private System.Windows.Forms.CheckBox chkIgnorePasswords;
        private System.Windows.Forms.CheckBox chkEnableImage;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkPauseClipboard;
        private System.Windows.Forms.CheckBox chkEnableExport;
        private System.Windows.Forms.PictureBox PicNotice;
        private System.Windows.Forms.ToolTip tooltipHelper;
        private System.Windows.Forms.CheckBox chkDarkTheme;
        private System.Windows.Forms.CheckBox chkStartWithWindows;
    }
}