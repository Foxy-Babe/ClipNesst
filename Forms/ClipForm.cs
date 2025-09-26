using ClipNest.Classes_Services; // Assuming ClipboardNotification is in this namespace
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClipNest.Forms
{
    public partial class ClipForm : Form
    {
        // Add this at the beginning of the ClipForm class
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // Turn on WS_EX_COMPOSITED
                return cp;
            }
        }


        private readonly DatabaseService _dbService;
        private List<ClipboardItem> _clipboardItems = new List<ClipboardItem>();
        private bool _shownMaxLimitWarning = false;

        public ClipForm()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            flowHistory.AutoScroll = true;

            // Enable double buffering for the FlowLayoutPanel itself
            SetDoubleBuffered(this);
            SetDoubleBuffered(flowHistory);
        }

        // Helper method to set DoubleBuffered property using reflection
        private static void SetDoubleBuffered(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        private void ClipForm_Load(object sender, EventArgs e)
        {
            RefreshItemCount();
            // Apply theme first
            UpdateUIFromSettings();

            SetPlaceholderText(txtSearch, "Search for recent copied texts...");
            ClipboardMonitor.StartMonitoring();
            ClipboardMonitor.ClipboardUpdate += OnClipboardChange;

            CleanupTestImages();

            /*if (!_dbService.VerifyImageStorage())
            {
                MessageBox.Show("Warning: Database may not be properly configured for image storage.",
                              "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }*/

            LoadHistoryFromDatabase();

        }



        private void CleanupTestImages()
        {
            try
            {
                string testImageStart = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9";
                _dbService.DeleteItemsWithContentStartingWith(testImageStart);
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetSafeLogPath("database_debug.log"), $"{DateTime.Now}: Error cleaning up test images - {ex.Message}\n");
            }
        }

        // In ClipForm.cs

        public void LoadHistoryFromDatabase()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(LoadHistoryFromDatabase));
                return;
            }

            var panelsToAdd = new List<Panel>();
            try
            {
                // 1. Get all data from the database first
                _clipboardItems = _dbService.GetAllItems()
                                            .OrderByDescending(i => i.IsPinned)
                                            .ThenByDescending(i => i.CreatedAt)
                                            .ToList();


                // Update item count label
                UpdateItemCount();

                // 2. Create all the UI panels in a temporary list (not on the form yet)
                foreach (var item in _clipboardItems)
                {
                    Panel panel = null;
                    if (item.IsImage)
                    {
                        try
                        {
                            string base64 = item.Content.Trim();
                            if (base64.Length % 4 > 0)
                                base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4), '=');

                            byte[] imageBytes = Convert.FromBase64String(base64);
                            using (var ms = new MemoryStream(imageBytes))
                            using (Image fullResImage = Image.FromStream(ms))
                            {
                                Image displayImage = ResizeImageIfNeeded(fullResImage);
                                panel = CreateImagePanel(displayImage, item.Id, item.IsPinned);
                            }
                        }
                        catch (Exception ex)
                        {
                            File.WriteAllText(GetSafeLogPath("load_error.log"),
                                $"{DateTime.Now}: Error creating panel for image item {item.Id} - {ex.Message}\n");
                        }
                    }
                    else
                    {
                        panel = CreateTextPanel(item.Content, item.Id, item.IsPinned);
                    }

                    if (panel != null)
                    {
                        panelsToAdd.Add(panel);
                    }
                }

                // 3. Now, update the UI in a single, efficient batch operation
                flowHistory.SuspendLayout();
                flowHistory.Controls.Clear();
                flowHistory.Controls.AddRange(panelsToAdd.ToArray());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load history: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                flowHistory.ResumeLayout(true);
            }
        }

        private string GetSafeLogPath(string fileName)
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipNest", "Logs");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, fileName);
        }


        private void UpdateItemCount()
        {
            int totalItems = _clipboardItems.Count;
            int pinnedItems = _clipboardItems.Count(i => i.IsPinned);

            lblItemCount.Text = $"Items: {totalItems} (Pinned: {pinnedItems})";
            lblItemCount.ForeColor = ThemeManager.TextColor;
        }


        private void RefreshItemCount()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(RefreshItemCount));
                return;
            }

            int totalItems = _clipboardItems.Count;
            int pinnedItems = _clipboardItems.Count(i => i.IsPinned);

            lblItemCount.Text = $"Items: {totalItems} (Pinned: {pinnedItems})";
            lblItemCount.ForeColor = ThemeManager.TextColor;
            lblItemCount.Refresh(); // Force immediate update
        }

        public void SetClipboardItems(List<ClipboardItem> items)
        {
            _clipboardItems = items;
        }

        private void LoadItemToUI(ClipboardItem item, int position)
        {
            try
            {
                if (item.IsImage)
                {
                    string base64 = item.Content.Trim();
                    if (base64.Length % 4 > 0)
                        base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4), '=');

                    byte[] imageBytes = Convert.FromBase64String(base64);

                    using (var ms = new MemoryStream(imageBytes))
                    {
                        Image fullResImage = Image.FromStream(ms);

                        // 🔽 Downscale only for UI display
                        Image displayImage = ResizeImageIfNeeded(fullResImage);

                        File.AppendAllText("image_verify.log",
                            $"{DateTime.Now}: Loaded image ID={item.Id} - Original: {fullResImage.Width}x{fullResImage.Height}, Display: {displayImage.Width}x{displayImage.Height}\n");

                        AddImageItemToUI(displayImage, item.Id, item.IsPinned, position);

                        fullResImage.Dispose(); // Clean up after extracting scaled copy
                    }
                }
                else
                {
                    AddClipboardItemToUI(item.Content, item.Id, item.IsPinned, position);
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText("load_error.log",
                    $"{DateTime.Now}: Error loading item {item.Id} - {ex.Message}\n{ex.StackTrace}\n");
            }
        }





        protected override void OnLoad(EventArgs e)
        {

            this.SuspendLayout();
            base.OnLoad(e);

            // Apply theme first
            UpdateUIFromSettings();

            SetPlaceholderText(txtSearch, "Search for recent copied texts...");
            ClipboardMonitor.StartMonitoring();
            ClipboardMonitor.ClipboardUpdate += OnClipboardChange;

            CleanupTestImages();

            /*if (!_dbService.VerifyImageStorage())
            {
                MessageBox.Show("Warning: Database may not be properly configured for image storage.",
                              "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }*/

            LoadHistoryFromDatabase();
            this.ResumeLayout(true);

        }

        // Add this method to handle resizing more smoothly
        protected override void OnResizeBegin(EventArgs e)
        {
            this.SuspendLayout();
            base.OnResizeBegin(e);
        }

        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResizeEnd(e);
            this.ResumeLayout(true);
            this.Refresh();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {

            // Stop clipboard monitoring
            ClipboardMonitor.ClipboardUpdate -= OnClipboardChange;
            ClipboardMonitor.StopMonitoring();

            base.OnFormClosing(e);
        }

        private Image ResizeImageIfNeeded(Image original)
        {
            const int MaxWidth = 800;
            const int MaxHeight = 800;

            if (original.Width <= MaxWidth && original.Height <= MaxHeight)
                return new Bitmap(original); // no resizing needed

            double ratioX = (double)MaxWidth / original.Width;
            double ratioY = (double)MaxHeight / original.Height;
            double ratio = Math.Min(ratioX, ratioY);

            int newWidth = (int)(original.Width * ratio);
            int newHeight = (int)(original.Height * ratio);

            Bitmap resized = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, newWidth, newHeight);
            }

            return resized;
        }




        private async void OnClipboardChange()
        {
            await Task.Delay(100);
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(OnClipboardChange));
                return;
            }

            if (Properties.Settings.Default.ClipboardPaused)
                return;

            try
            {
                if (Clipboard.ContainsText())
                {
                    string text = Clipboard.GetText();
                    if (!string.IsNullOrWhiteSpace(text) &&
                        !_clipboardItems.Any(i => i.Content == text && !i.IsImage))
                    {
                        if (Properties.Settings.Default.IgnoreCopiedPasswords && LooksLikePassword(text))
                            return;

                        var itemId = _dbService.AddClipboardItem(text, false);
                        var newItem = new ClipboardItem
                        {
                            Id = itemId,
                            Content = text,
                            IsImage = false,
                            IsPinned = false,
                            CreatedAt = DateTime.Now
                        };

                        // ✅ Tagging logic if enabled
                        if (Properties.Settings.Default.EnableTagging)
                        {
                            string tag = GetTagForText(text);
                            if (!string.IsNullOrEmpty(tag))
                            {
                                AddTagToItem(itemId, tag);
                                newItem.Tags.Add(tag); // store in memory
                            }
                        }

                        int insertPosition = _clipboardItems.Count(i => i.IsPinned);
                        _clipboardItems.Insert(insertPosition, newItem);
                        AddClipboardItemToUI(text, itemId, false, insertPosition);

                        RefreshItemCount();
                        EnforceMaxHistoryLimit(); // ✅

                    }
                }
                else if (Properties.Settings.Default.EnableImageCapture &&
                    (Clipboard.ContainsImage() || Clipboard.ContainsFileDropList()))
                {
                    Image clipboardImage = null;

                    if (Clipboard.ContainsImage())
                    {
                        clipboardImage = Clipboard.GetImage();
                    }
                    else if (Clipboard.ContainsFileDropList())
                    {
                        var files = Clipboard.GetFileDropList();
                        foreach (string file in files)
                        {
                            if (IsImageFile(file))
                            {
                                try
                                {
                                    clipboardImage = Image.FromFile(file);
                                    break;
                                }
                                catch (Exception ex)
                                {
                                    File.WriteAllText(GetSafeLogPath("ClipBoard_debug.log"),
                                        $"{DateTime.Now}: Error loading image file {file} - {ex.Message}\n");
                                }
                            }
                        }
                    }

                    if (clipboardImage == null)
                    {
                        File.WriteAllText(GetSafeLogPath("ClipBoard_debug.log"),
                            $"{DateTime.Now}: No valid image found in clipboard\n");
                        return;
                    }

                    if (clipboardImage.Width < 10 || clipboardImage.Height < 10)
                    {
                        clipboardImage.Dispose();
                        return;
                    }

                    byte[] imageBytes;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        clipboardImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // 🔁 Save full-res
                        imageBytes = ms.ToArray();
                    }

                    string base64 = Convert.ToBase64String(imageBytes);
                    if (string.IsNullOrEmpty(base64))
                    {
                        File.WriteAllText(GetSafeLogPath("ClipBoard_debug.log"),
                            $"{DateTime.Now}: Failed to convert image to base64\n");
                        clipboardImage.Dispose();
                        return;
                    }

                    if (!_clipboardItems.Any(i => i.Content == base64 && i.IsImage))
                    {
                        var itemId = _dbService.AddClipboardItem(base64, true);
                        var newItem = new ClipboardItem
                        {
                            Id = itemId,
                            Content = base64,
                            IsImage = true,
                            IsPinned = false,
                            OriginalWidth = clipboardImage.Width,
                            OriginalHeight = clipboardImage.Height,
                            CreatedAt = DateTime.Now
                        };

                        int insertPosition = _clipboardItems.Count(i => i.IsPinned);
                        _clipboardItems.Insert(insertPosition, newItem);

                        RefreshItemCount();
                        EnforceMaxHistoryLimit(); // ✅


                        // 🔽 Downscale just for UI
                        Image displayImage = ResizeImageIfNeeded(clipboardImage);
                        AddImageItemToUI(displayImage, itemId, false, insertPosition);
                    }

                    clipboardImage.Dispose();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Clipboard error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private bool IsImageFile(string filePath)
        {
            string extension = Path.GetExtension(filePath)?.ToLower();
            return extension != null &&
                   (extension == ".jpg" || extension == ".jpeg" ||
                    extension == ".png" || extension == ".bmp" ||
                    extension == ".gif" || extension == ".tiff");
        }


        private bool IsBase64Image(string s)
        {
            // A more robust check for base64 image string.
            // StartsWith "iVBORw0KGgo" is common for PNGs base64 encoded.
            // You might need to expand this for other image formats if necessary.
            return !string.IsNullOrWhiteSpace(s) && s.Length > 100 &&
                   (s.StartsWith("iVBORw0KGgo") || s.StartsWith("/9j/")); // Common PNG and JPEG starts
        }




        private bool LooksLikePassword(string input)
        {
            // Very basic heuristics (can be improved)
            if (input.Length < 6) return false; // too short to be a real password

            bool hasDigit = input.Any(char.IsDigit);
            bool hasSymbol = input.Any(ch => !char.IsLetterOrDigit(ch));
            bool hasUpper = input.Any(char.IsUpper);
            bool hasLower = input.Any(char.IsLower);

            // Password-like: long enough, mix of char types, no spaces
            return input.Length >= 8 && hasDigit && hasSymbol && hasUpper && hasLower && !input.Contains(" ");
        }


        private byte[] ImageToByteArray(Image img)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    img.Save(ms, img.RawFormat);
                    return ms.ToArray(); // Already returns a new array, no need to reset position here.
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText("image_conversion.log", $"{DateTime.Now}: Error converting image to byte array - {ex.Message}\n");
                return null;
            }
        }

        private Image ByteArrayToImage(byte[] byteArrayIn)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(byteArrayIn))
                {
                    // Ensure the stream position is at the beginning before creating the image
                    ms.Seek(0, SeekOrigin.Begin); // IMPORTANT: Reset stream position
                    return new Bitmap(Image.FromStream(ms));
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetSafeLogPath("Image_debug.log"), $"{DateTime.Now}: Error converting byte array to image - {ex.Message}\n");
                return null;
            }
        }


        private Panel CreateImagePanel(Image img, int itemId, bool isPinned)
        {


            Panel panel = new Panel
            {
                Name = "pnlClip", // <-- ADD THIS NAME
                Height = 120,
                Padding = new Padding(2),
                Tag = itemId,
                BorderStyle = BorderStyle.FixedSingle,

            };
            SetDoubleBuffered(panel);

            // Fix: Set width after layout is stable
            BeginInvoke(new Action(() =>
            {
                if (!panel.IsDisposed)
                    panel.Width = flowHistory.ClientSize.Width - 6;
            }));

            if (isPinned)
            {
                panel.BackColor = ThemeManager.PinnedItemColor;
            }
            else
            {
                panel.BackColor = ThemeManager.PanelBackColor;
            }

            // Maintain aspect ratio
            int picWidth = 120;
            int picHeight = 120;
            if (img.Width > img.Height)
            {
                picHeight = (int)(120 * ((double)img.Height / img.Width));
            }
            else
            {
                picWidth = (int)(120 * ((double)img.Width / img.Height));
            }

            PictureBox pic = new PictureBox
            {
                Name = "picImage", // <-- ADD THIS NAME
                Image = new Bitmap(img),
                Width = picWidth,
                Height = picHeight,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Left,
                BackColor = ThemeManager.PanelBackColor
            };
            SetDoubleBuffered(pic);

            // Handle image disposal when panel is removed
            panel.Disposed += (sender, e) =>
            {
                if (pic.Image != null)
                {
                    pic.Image.Dispose();
                }
            };

            // Button container
            Panel buttonPanel = new Panel
            {
                Name = "pnlButtons", // <-- ADD THIS NAME
                Width = 200,
                Dock = DockStyle.Right,
                Padding = new Padding(10, 5, 10, 5),
                BackColor = ThemeManager.PanelBackColor
            };
            SetDoubleBuffered(buttonPanel);

            Button btnDelete = CreateThemeButton("btnDelete", "X", 40, 100, new Point(18, panel.Height - 120));
            Button btnSave = CreateThemeButton("btnSave", "Save", 60, 100, new Point(64, panel.Height - 120));
            Button btnCopy = CreateThemeButton("btnCopy", "Copy", 60, 100, new Point(130, panel.Height - 120));


            btnSave.Click += (s, e) =>
            {
                try
                {
                    var item = _clipboardItems.FirstOrDefault(i => i.Id == itemId);
                    if (item == null) return;

                    byte[] imageBytes = Convert.FromBase64String(item.Content);
                    using (var ms = new MemoryStream(imageBytes))
                    {
                        using (Image fullImage = Image.FromStream(ms))
                        {
                            SaveImageToFile(fullImage);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to save image: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCopy.Click += (s, e) =>
            {
                try
                {
                    var item = _clipboardItems.FirstOrDefault(i => i.Id == itemId);
                    if (item == null) return;

                    byte[] imageBytes = Convert.FromBase64String(item.Content);
                    string tempPath = Path.Combine(Path.GetTempPath(), $"ClipboardImage_{Guid.NewGuid():N}.png");
                    File.WriteAllBytes(tempPath, imageBytes);

                    Image fullImage;
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        fullImage = new Bitmap(Image.FromStream(ms));
                    }

                    DataObject dataObj = new DataObject();
                    dataObj.SetImage(fullImage);

                    var fileDropList = new System.Collections.Specialized.StringCollection();
                    fileDropList.Add(tempPath);
                    dataObj.SetFileDropList(fileDropList);

                    Clipboard.Clear();
                    Clipboard.SetDataObject(dataObj, true);

                    ToolTip copiedTip = new ToolTip();
                    copiedTip.Show("Image copied (full + file)!", btnCopy, 0, -20, 2500);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to copy image: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnDelete.Click += (s, e) => DeleteItem(panel, itemId);

            // Add buttons to their container
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnSave);
            buttonPanel.Controls.Add(btnCopy);

            panel.Controls.Add(pic);
            panel.Controls.Add(buttonPanel);

            return panel;
        }

        private List<string> GetTagsForItem(int itemId)
        {
            try
            {
                return _dbService.GetTagsForItem(itemId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to get tags: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<string>();
            }
        }

        private void AddTagToItem(int itemId, string tagName)
        {
            try
            {
                _dbService.AddTag(itemId, tagName);
                // Optionally update the in-memory item
                var item = _clipboardItems.FirstOrDefault(i => i.Id == itemId);
                if (item != null && !item.Tags.Contains(tagName))
                {
                    item.Tags.Add(tagName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add tag: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateTextPanel(string text, int itemId, bool isPinned)
        {
            bool darkTheme = Properties.Settings.Default.DarkThemeEnabled;

            Panel panel = new Panel
            {
                Name = "pnlClip", // <-- ADD THIS NAME
                Height = 60,
                Width = flowHistory.Width - 25,
                Padding = new Padding(3),
                Tag = itemId,
                BorderStyle = BorderStyle.FixedSingle,


            };
            SetDoubleBuffered(panel);

            if (isPinned)
            {
                panel.BackColor = ThemeManager.PinnedItemColor;
            }
            else if (Properties.Settings.Default.EnableTagging)
            {
                string tag = GetTagForText(text);
                if (!string.IsNullOrEmpty(tag))
                {
                    panel.BackColor = ThemeManager.PanelBackColor;
                }
            }

            // Create a container panel for the text
            Panel textContainer = new Panel
            {
                Name = "txtContain", // <-- ADD THIS NAME
                Dock = DockStyle.Fill,
                Padding = new Padding(5, 0, 180, 20), // Right padding for buttons, bottom for tag
                BackColor = ThemeManager.PanelBackColor

            };
            SetDoubleBuffered(textContainer);

            Label lblText = new Label
            {
                Name = "lblTxt", // <-- ADD THIS NAME
                Text = text,
                Dock = DockStyle.Fill,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F),
                TextAlign = ContentAlignment.MiddleLeft,
                MaximumSize = new Size(320, 0),
                ForeColor = ThemeManager.TextColor

            };
            SetDoubleBuffered(lblText);

            // Button panel
            Panel buttonPanel = new Panel
            {
                Name = "pnlButtons", // <-- ADD THIS NAME
                Width = 200,
                Dock = DockStyle.Right,
                Padding = new Padding(10, 5, 10, 5),
                BackColor = ThemeManager.PanelBackColor


            };
            SetDoubleBuffered(buttonPanel);

            Button btnDelete = CreateThemeButton("btnDelete", "X", 40, 33, new Point(18, panel.Height - 27));
            Button btnPin = CreateThemeButton("btnPin", isPinned ? "Unpin" : "Pin", 60, 33, new Point(64, panel.Height - 27));
            Button btnCopy = CreateThemeButton("btnCopy", "Copy", 60, 33, new Point(130, panel.Height - 27));


            // Add tag label (positioned at bottom left)
            if (Properties.Settings.Default.EnableTagging)
            {
                List<string> tags = GetTagsForItem(itemId);
                foreach (string tag in tags)
                {
                    Label lblTag = new Label
                    {
                        Name = "lblTag",
                        Text = $"[{tag}]",
                        AutoSize = true,
                        ForeColor = ThemeManager.GetTagColor(tag),
                        Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                        Location = new Point(3, panel.Height - 16),
                        Anchor = AnchorStyles.Left | AnchorStyles.Bottom,
                    };
                    SetDoubleBuffered(lblTag);
                    panel.Controls.Add(lblTag);
                }
            }

            btnDelete.Click += (s, e) => DeleteItem(panel, itemId);
            btnCopy.Click += (s, e) => CopyTextToClipboard(text);
            btnPin.Click += (s, e) => TogglePinStatus(panel, itemId, btnPin, text);

            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnPin);
            buttonPanel.Controls.Add(btnCopy);

            textContainer.Controls.Add(lblText);
            panel.Controls.Add(buttonPanel);
            panel.Controls.Add(textContainer);

            buttonPanel.BringToFront();

            return panel;
        }

        private Button CreateThemeButton(string name, string text, int width, int height, Point location)
        {
            var button = new Button
            {
                Name = name,
                Text = text,
                Width = width,
                Height = height,
                Location = location,
                Anchor = AnchorStyles.Right,
                Margin = new Padding(10, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };

            // Apply theme-specific settings
            switch (name)
            {
                case "btnDelete":
                    button.BackColor = ThemeManager.ButtonDelete;
                    button.ForeColor = ThemeManager.ButtonDeleteText;
                    button.FlatAppearance.BorderColor = ThemeManager.ButtonDeleteText;
                    button.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                        Math.Min(255, ThemeManager.ButtonDelete.R + 30),
                        Math.Min(255, ThemeManager.ButtonDelete.G + 30),
                        Math.Min(255, ThemeManager.ButtonDelete.B + 30));
                    break;
                case "btnPin":
                    button.BackColor = ThemeManager.ButtonPin;
                    button.ForeColor = ThemeManager.ButtonPinText;
                    button.FlatAppearance.BorderColor = ThemeManager.ButtonPinBorder;
                    button.FlatAppearance.MouseOverBackColor = ThemeManager.ButtonPinMouseOver;
                    break;
                case "btnCopy":
                    button.BackColor = ThemeManager.ButtonCopy;
                    button.ForeColor = ThemeManager.ButtonCopyText;
                    button.FlatAppearance.BorderColor = ThemeManager.ButtonCopyBorder;
                    button.FlatAppearance.MouseOverBackColor = ThemeManager.ButtonCopyMouseOver;
                    break;
                case "btnSave":
                    button.BackColor = ThemeManager.SaveButtonColor;
                    button.ForeColor = ThemeManager.SaveButtonText;
                    button.FlatAppearance.BorderColor = ThemeManager.SaveButtonBorder;
                    button.FlatAppearance.MouseOverBackColor = ThemeManager.SaveButtonMouseOver;
                    break;
                default:
                    button.BackColor = ThemeManager.ButtonBackColor;
                    button.ForeColor = ThemeManager.ButtonTextColor;
                    button.FlatAppearance.BorderColor = ThemeManager.BorderColor;
                    break;
            }

            return button;
        }

        private void AddImageItemToUI(Image img, int itemId, bool isPinned, int? insertPosition = null)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => AddImageItemToUI(img, itemId, isPinned, insertPosition)));
                    return;
                }

                File.WriteAllText(GetSafeLogPath("UI_debug.log"), $"{DateTime.Now}: Adding image to UI (ID: {itemId}, Size: {img.Width}x{img.Height})\n");

                Panel panel = CreateImagePanel(img, itemId, isPinned);

                // Handle image disposal when panel is disposed
                panel.Disposed += (sender, e) =>
                {
                    if (img != null)
                    {
                        img.Dispose();
                    }
                };

                if (insertPosition.HasValue)
                {
                    flowHistory.Controls.Add(panel);
                    flowHistory.Controls.SetChildIndex(panel, insertPosition.Value);
                }
                else
                {
                    flowHistory.Controls.Add(panel);
                    flowHistory.Controls.SetChildIndex(panel, 0);
                }

                panel.Refresh();
                File.WriteAllText(GetSafeLogPath("UI_debug.log"), $"{DateTime.Now}: Successfully added image panel to UI\n");
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetSafeLogPath("UI_debug.log"), $"{DateTime.Now}: Error adding image to UI - {ex.Message}\n{ex.StackTrace}\n");
            }
        }

        private void AddClipboardItemToUI(string text, int itemId, bool isPinned, int? insertPosition = null)
        {
            try
            {
                if (this.InvokeRequired)
                {
                    this.Invoke(new Action(() => AddClipboardItemToUI(text, itemId, isPinned, insertPosition)));
                    return;
                }

                Panel panel = CreateTextPanel(text, itemId, isPinned);

                if (insertPosition.HasValue)
                {
                    flowHistory.Controls.Add(panel);
                    flowHistory.Controls.SetChildIndex(panel, insertPosition.Value);
                }
                else
                {
                    flowHistory.Controls.Add(panel);
                    flowHistory.Controls.SetChildIndex(panel, 0);
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(GetSafeLogPath("UI_debug.log"), $"{DateTime.Now}: Error adding text item to UI - {ex.Message}\n");
            }
        }

        // Add these methods to the ClipForm class

        private void SaveImageToFile(Image img)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg|Bitmap Image (*.bmp)|*.bmp";
                sfd.FileName = "ClipboardImage.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var ext = Path.GetExtension(sfd.FileName).ToLower();
                        System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                        if (ext == ".jpg" || ext == ".jpeg")
                            format = System.Drawing.Imaging.ImageFormat.Jpeg;
                        else if (ext == ".bmp")
                            format = System.Drawing.Imaging.ImageFormat.Bmp;

                        img.Save(sfd.FileName, format);
                        MessageBox.Show("Image saved successfully!", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Failed to save image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void CopyImageToClipboard(Image img)
        {
            try
            {
                Clipboard.SetImage(img);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to copy image to clipboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TogglePinStatus(Panel panel, int itemId, Button btnPin, string text)
        {
            bool newPinStatus = !_clipboardItems.First(i => i.Id == itemId).IsPinned;

            try
            {
                _dbService.UpdatePinnedStatus(itemId, newPinStatus);
                var item = _clipboardItems.First(i => i.Id == itemId);
                item.IsPinned = newPinStatus;
                item.CreatedAt = DateTime.Now; // Update timestamp for sorting

                // Remove from current position
                _clipboardItems.Remove(item);
                flowHistory.Controls.Remove(panel);

                // Reinsert at correct position
                if (newPinStatus)
                {
                    // Add to top if pinning
                    _clipboardItems.Insert(0, item);
                    if (item.IsImage)
                        AddImageItemToUI(ByteArrayToImage(Convert.FromBase64String(item.Content)), itemId, true, 0);
                    else
                        AddClipboardItemToUI(item.Content, itemId, true, 0);
                }
                else
                {
                    // Add after pinned items if unpinning
                    int insertPosition = _clipboardItems.TakeWhile(i => i.IsPinned).Count();
                    _clipboardItems.Insert(insertPosition, item);
                    if (item.IsImage)
                        AddImageItemToUI(ByteArrayToImage(Convert.FromBase64String(item.Content)), itemId, false, insertPosition);
                    else
                        AddClipboardItemToUI(item.Content, itemId, false, insertPosition);
                }

                RefreshItemCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update pin status: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DeleteItem(Panel panel, int itemId)
        {
            try
            {
                _dbService.DeleteItem(itemId);
                _clipboardItems.RemoveAll(i => i.Id == itemId);
                flowHistory.Controls.Remove(panel);
                RefreshItemCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetTagForText(string text)
        {
            if (Uri.IsWellFormedUriString(text, UriKind.Absolute))
                return "URL";

            if (Regex.IsMatch(text, @"^[\w\.\-]+@[\w\-]+\.[\w\-]+$"))
                return "Email";

            // Improved code detection: more common keywords, multi-line consideration
            if (text.Contains(";") || text.Contains("{") || text.Contains("=>") || text.Contains("public ") ||
                text.Contains("class ") || text.Contains("def ") || text.Contains("function ") || text.Contains("#include"))
                return "Code";

            return null;
        }


        private void btnClear_Click(object sender, EventArgs e)
        {
            if (flowHistory.Controls.Count == 0)
            {
                MessageBox.Show("There is nothing to clear.", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var result = MessageBox.Show("Are you sure you want to clear all clipboard history?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                // Remove all items from the database
                foreach (var item in _clipboardItems.ToList())
                {
                    _dbService.DeleteItem(item.Id);
                }
                _clipboardItems.Clear();
                flowHistory.Controls.Clear();
                RefreshItemCount();
            }
        }

        private void ClipForm_Resize(object sender, EventArgs e)
        {



        }




        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            string query = txtSearch.Text.ToLower();
            foreach (Control panel in flowHistory.Controls)
            {
                if (panel is Panel p)
                {
                    // Find the label containing the text, considering it might be lblTag or lblText
                    Label lblText = p.Controls.OfType<Label>().Where(l => l.Name != "lblTag").FirstOrDefault(); // Assuming lblText is not named lblTag
                    if (lblText == null) lblText = p.Controls.OfType<Label>().FirstOrDefault(); // Fallback if name isn't set

                    // Also check for image panels (they won't have a label for text)
                    if (lblText != null)
                    {
                        p.Visible = lblText.Text.ToLower().Contains(query);
                    }
                    else if (p.Controls.OfType<PictureBox>().Any())
                    {
                        // For images, if you want to search, you'd need a way to tag them
                        // For now, images are hidden if a search query is present
                        p.Visible = string.IsNullOrEmpty(query);
                    }
                }
            }


        }

        // Add this method to simulate placeholder functionality
        private void SetPlaceholderText(TextBox textBox, string placeholder)
        {
            textBox.ForeColor = Color.Gray;
            textBox.Text = placeholder;

            textBox.GotFocus += (s, e) =>
            {
                if (textBox.Text == placeholder)
                {
                    textBox.Text = string.Empty;
                    textBox.ForeColor = Color.Black;
                }
            };

            textBox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Color.Gray;
                }
            };
        }



        private void btnExport_Click(object sender, EventArgs e)
        {
            string defaultExportPath = Properties.Settings.Default.DefaultExportPath;
            string exportFileName = "ClipNest_History.txt";

            // Build clipboardHistory as a list of strings (text only, skip images)
            var clipboardHistory = _clipboardItems
                .Where(i => !i.IsImage)
                .Select(i => i.Content)
                .ToList();

            if (!string.IsNullOrEmpty(defaultExportPath) && Directory.Exists(defaultExportPath))
            {
                // Export directly to the default folder
                string fullPath = Path.Combine(defaultExportPath, exportFileName);
                try
                {
                    File.WriteAllLines(fullPath, clipboardHistory);
                    MessageBox.Show($"History exported successfully to:\n{fullPath}", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export: {ex.Message}", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // Show SaveFileDialog if no default path is set or path is invalid
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Text File (*.txt)|*.txt";
                    sfd.FileName = exportFileName;

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        try
                        {
                            File.WriteAllLines(sfd.FileName, clipboardHistory);
                            MessageBox.Show("Exported successfully!", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Failed to export: {ex.Message}", "ClipNest", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        // Add this method to the ClipForm class
        // Add this new method
        private void UpdateUIFromSettings()
        {
            btnExport.Visible = Properties.Settings.Default.EnableHistoryExport;

            if (Properties.Settings.Default.DarkThemeEnabled)
            {
                ThemeManager.SetDarkTheme();
            }
            else
            {
                ThemeManager.SetLightTheme();
            }

            ApplyThemeToForm();
        }

        private void ApplyThemeToForm()
        {
            // Apply to main form
            this.BackColor = ThemeManager.FormBackground;
            flowHistory.BackColor = ThemeManager.FormBackground;



            // Apply to controls
            txtSearch.BackColor = ThemeManager.TxtSearch;
            btnClear.BackColor = ThemeManager.ButtonClear;
            btnExport.BackColor = ThemeManager.ButtonExport;
            btnExport.ForeColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;
            btnClear.ForeColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;
            labelc.ForeColor = Properties.Settings.Default.DarkThemeEnabled ? Color.White : Color.Black;

            // Apply to all existing panels
            foreach (Control control in flowHistory.Controls)
            {
                ApplyThemeToPanel(control);
            }
        }

        private void ApplyThemeToPanel(Control panel)
        {
            if (panel is Panel pnl)
            {
                var item = _clipboardItems.FirstOrDefault(i => i.Id == (int)pnl.Tag);

                // Skip pinned items (they have their own color)
                if (item == null || !item.IsPinned)
                {
                    pnl.BackColor = ThemeManager.PanelClip;
                }

                // Find txtContain panel if it exists
                var txtContain = pnl.Controls.Find("txtContain", true).FirstOrDefault();
                if (txtContain != null)
                {
                    txtContain.BackColor = ThemeManager.TxtContain;
                }

                // Apply to buttons
                foreach (Control control in pnl.Controls)
                {
                    if (control is Button button)
                    {
                        switch (button.Name)
                        {
                            case "btnDelete":
                                button.BackColor = ThemeManager.ButtonDelete;
                                button.ForeColor = Color.White;
                                break;
                            case "btnPin":
                                button.BackColor = ThemeManager.ButtonPin;
                                button.ForeColor = Color.White;
                                break;
                            case "btnCopy":
                            case "btnSave":
                                button.BackColor = ThemeManager.ButtonCopy;
                                button.ForeColor = Color.White;
                                break;
                            default:
                                button.BackColor = ThemeManager.ButtonBackColor;
                                button.ForeColor = ThemeManager.ButtonTextColor;
                                break;
                        }
                    }
                }
            }
        }


        public void OnSettingsChanged()
        {
            UpdateUIFromSettings();

            LoadHistoryFromDatabase(); // Refresh the UI to apply new theme
        }








        // In ClipForm.cs


        private void EnforceMaxHistoryLimit()
        {
            int maxCount = Properties.Settings.Default.MaxHistoryCount;
            var nonPinnedItems = _clipboardItems.Where(i => !i.IsPinned).ToList();

            if (_clipboardItems.Count >= maxCount && !_shownMaxLimitWarning)
            {
                _shownMaxLimitWarning = true;

                string message =
                    $"You’ve reached your clipboard limit of {maxCount} items.\n" +
                    "Old (non-pinned) items will be deleted when new items are copied.\n" +
                    "Increase this limit in Settings.";

                if (this.WindowState == FormWindowState.Minimized || !this.Visible)
                {
                    TrayIcon.BalloonTipText = message;
                    TrayIcon.ShowBalloonTip(4000);
                }
                else
                {
                    MessageBox.Show(message, "Max History Limit Reached",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            while (_clipboardItems.Count > maxCount && nonPinnedItems.Any())
            {
                var oldest = nonPinnedItems.Last();
                var panelToRemove = flowHistory.Controls
                    .OfType<Panel>()
                    .FirstOrDefault(p => (int)p.Tag == oldest.Id);

                if (panelToRemove != null)
                    flowHistory.Controls.Remove(panelToRemove);

                _dbService.DeleteItem(oldest.Id);
                _clipboardItems.Remove(oldest);
                nonPinnedItems.Remove(oldest);
            }
        }

        private void CopyTextToClipboard(string text)
        {
            try
            {
                Clipboard.SetText(text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to copy text to clipboard: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }


}
