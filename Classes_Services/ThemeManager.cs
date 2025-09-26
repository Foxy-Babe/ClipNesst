using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClipNest.Classes_Services
{
    public static class ThemeManager
    {

        // Common Theme Properties (used across forms)
        public static Color TextColor { get; private set; }
        public static Color ButtonBackColor { get; private set; }
        public static Color ButtonTextColor { get; private set; }
        public static Color BorderColor { get; private set; }
        public static Color PanelBackColor { get; private set; }
        public static Color PinnedItemColor { get; private set; }

        // Button-specific properties
        public static Color ButtonDelete { get; private set; }
        public static Color ButtonDeleteText { get; private set; }
        public static Color ButtonPin { get; private set; }
        public static Color ButtonPinText { get; private set; }
        public static Color ButtonPinBorder { get; private set; }
        public static Color ButtonPinMouseOver { get; private set; }
        public static Color ButtonCopy { get; private set; }
        public static Color ButtonCopyText { get; private set; }
        public static Color ButtonCopyBorder { get; private set; }
        public static Color ButtonCopyMouseOver { get; private set; }
        public static Color SaveButtonColor { get; private set; }
        public static Color SaveButtonText { get; private set; }
        public static Color SaveButtonBorder { get; private set; }
        public static Color SaveButtonMouseOver { get; private set; }

        // Tag-specific colors
        public static Color UrlTagColor { get; private set; }
        public static Color EmailTagColor { get; private set; }
        public static Color CodeTagColor { get; private set; }

        // Form-specific colors
        public static Color FormBackground { get; private set; }
        public static Color flowHis { get; private set; }
        public static Color PanelClip { get; private set; }
        public static Color TxtContain { get; private set; }
        public static Color Sidebar { get; private set; }
        public static Color NavButtons { get; private set; }
        public static Color ButtonExport { get; private set; }
        public static Color ButtonClear { get; private set; }
        public static Color TxtSearch { get; private set; }
        public static Color ClipFormBG { get; private set; }
        public static Color SettingsPanel { get; private set; }
        public static Color SettingsForm { get; private set; }
        public static Color SettingsTextBox { get; private set; }
        public static Color SettingsBrowseButton { get; private set; }
        public static Color SettingsSaveButton { get; private set; }
        public static Color pnlShow { get; private set; }
        public static Color NavButtonsBorderColor { get; private set; }
        public static Color ToolTip { get; private set; }

        static ThemeManager()
        {
            SetLightTheme();
        }

        public static void SetDarkTheme()
        {
            // Common Colors
            TextColor = Color.WhiteSmoke;
            ButtonBackColor = Color.FromArgb(63, 63, 70);
            ButtonTextColor = Color.White;
            BorderColor = Color.FromArgb(63, 63, 70);
            PanelBackColor = Color.FromArgb(30, 30, 30);
            PinnedItemColor = Color.Goldenrod;

            // Button Colors - Dark Theme
            ButtonDelete = Color.FromArgb(70, 35, 35);
            ButtonDeleteText = Color.FromArgb(255, 128, 128);
            ButtonPin = Color.FromArgb(45, 60, 80);
            ButtonPinText = Color.FromArgb(180, 200, 240);
            ButtonPinBorder = Color.FromArgb(80, 100, 130);
            ButtonPinMouseOver = Color.FromArgb(55, 75, 100);
            ButtonCopy = Color.FromArgb(50, 50, 60);
            ButtonCopyText = Color.FromArgb(200, 200, 220);
            ButtonCopyBorder = Color.FromArgb(100, 100, 120);
            ButtonCopyMouseOver = Color.FromArgb(60, 60, 70);
            SaveButtonColor = Color.FromArgb(45, 60, 80);
            SaveButtonText = Color.FromArgb(180, 200, 240);
            SaveButtonBorder = Color.FromArgb(80, 100, 130);
            SaveButtonMouseOver = Color.FromArgb(55, 75, 100);

            // Tag colors
            UrlTagColor = Color.LightSkyBlue;
            EmailTagColor = Color.LightSalmon;
            CodeTagColor = Color.LightGreen;

            // Form Colors
            FormBackground = Color.FromArgb(30, 30, 30);
            ClipFormBG = Color.FromArgb(31, 31, 31);
            flowHis = Color.FromArgb(30, 30, 30);
            PanelClip = Color.FromArgb(41, 41, 41);
            TxtContain = Color.FromArgb(46, 46, 46);
            Sidebar = Color.FromArgb(25, 25, 25);
            NavButtons = Color.FromArgb(25, 25, 25);
            NavButtonsBorderColor = Color.FromArgb(25, 25, 25);
            ButtonExport = Color.FromArgb(40, 40, 40);
            ButtonClear = Color.FromArgb(40, 40, 40);
            TxtSearch = Color.FromArgb(45, 45, 48);
            SettingsPanel = Color.FromArgb(30, 30, 30);
            SettingsForm = Color.FromArgb(29, 29, 29);
            SettingsTextBox = Color.FromArgb(60, 60, 60);
            SettingsBrowseButton = Color.FromArgb(80, 80, 80);
            SettingsSaveButton = Color.FromArgb(70, 70, 70);
            pnlShow = Color.FromArgb(30, 30, 30);
            ToolTip = Color.FromArgb(40, 40, 40);
        }

        public static void SetLightTheme()
        {
            // Common Colors
            TextColor = SystemColors.ControlText;
            ButtonBackColor = SystemColors.ControlLight;
            ButtonTextColor = Color.Black;
            BorderColor = SystemColors.ControlDark;
            PanelBackColor = Color.FromArgb(240, 240, 240);
            PinnedItemColor = Color.FromArgb(176, 200, 240);

            // Button Colors - Light Theme (as requested)
            ButtonDelete = Color.FromArgb(255, 235, 235);
            ButtonDeleteText = Color.FromArgb(230, 74, 74);
            ButtonPin = Color.FromArgb(227, 236, 248);
            ButtonPinText = Color.FromArgb(68, 68, 68);
            ButtonPinBorder = Color.FromArgb(155, 180, 214);
            ButtonPinMouseOver = Color.FromArgb(215, 227, 247);
            ButtonCopy = Color.FromArgb(247, 247, 247);
            ButtonCopyText = Color.FromArgb(68, 68, 68);
            ButtonCopyBorder = Color.FromArgb(176, 176, 176);
            ButtonCopyMouseOver = Color.FromArgb(237, 237, 237);
            SaveButtonColor = Color.FromArgb(227, 236, 248);
            SaveButtonText = Color.FromArgb(68, 68, 68);
            SaveButtonBorder = Color.FromArgb(155, 180, 214);
            SaveButtonMouseOver = Color.FromArgb(215, 227, 247);

            // Tag colors
            UrlTagColor = Color.DodgerBlue;
            EmailTagColor = Color.DarkOrange;
            CodeTagColor = Color.DarkGreen;

            // Form Colors
            FormBackground = Color.FromArgb(220, 220, 220);
            PanelClip = Color.FromArgb(207, 207, 207);
            TxtContain = Color.FromArgb(207, 207, 207);
            Sidebar = Color.FromArgb(207, 207, 207);
            NavButtons = Color.FromArgb(207, 207, 207);
            NavButtonsBorderColor = Color.FromArgb(207, 207, 207);
            ButtonExport = Color.FromArgb(189, 195, 199);
            ButtonClear = Color.FromArgb(189, 195, 199);
            TxtSearch = Color.White;
            SettingsPanel = Color.FromArgb(220, 220, 220);
            SettingsForm = Color.FromArgb(227, 227, 227);
            SettingsTextBox = Color.White;
            SettingsBrowseButton = Color.FromArgb(210, 210, 210);
            SettingsSaveButton = Color.FromArgb(200, 200, 200);
            pnlShow = Color.FromArgb(220, 220, 220);
            ToolTip = Color.FromArgb(245, 250, 255);
        }

        public static Color GetTagColor(string tagName)
        {
            if (tagName == "URL")
                return UrlTagColor;
            else if (tagName == "Email")
                return EmailTagColor;
            else if (tagName == "Code")
                return CodeTagColor;
            else
                return TextColor;
        }

        public static void ApplyThemeToControl(Control control)
        {
            if (control is Button button)
            {
                // Apply button colors based on button name
                switch (button.Name)
                {
                    case "btnDelete":
                        button.BackColor = ButtonDelete;
                        button.ForeColor = ButtonDeleteText;
                        button.FlatAppearance.BorderColor = ButtonDeleteText;
                        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                            Math.Min(255, ButtonDelete.R + 30),
                            Math.Min(255, ButtonDelete.G + 30),
                            Math.Min(255, ButtonDelete.B + 30));
                        break;
                    case "btnPin":
                        button.BackColor = ButtonPin;
                        button.ForeColor = ButtonPinText;
                        button.FlatAppearance.BorderColor = ButtonPinBorder;
                        button.FlatAppearance.MouseOverBackColor = ButtonPinMouseOver;
                        break;
                    case "btnCopy":
                        button.BackColor = ButtonCopy;
                        button.ForeColor = ButtonCopyText;
                        button.FlatAppearance.BorderColor = ButtonCopyBorder;
                        button.FlatAppearance.MouseOverBackColor = ButtonCopyMouseOver;
                        break;
                    case "btnSave":
                        button.BackColor = SaveButtonColor;
                        button.ForeColor = SaveButtonText;
                        button.FlatAppearance.BorderColor = SaveButtonBorder;
                        button.FlatAppearance.MouseOverBackColor = SaveButtonMouseOver;
                        break;
                    default:
                        button.BackColor = ButtonBackColor;
                        button.ForeColor = ButtonTextColor;
                        button.FlatAppearance.BorderColor = BorderColor;
                        break;
                }

                button.FlatStyle = FlatStyle.Flat;
            }
            else if (control is TextBox textBox)
            {
                textBox.BackColor = PanelBackColor;
                textBox.ForeColor = TextColor;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (control is Label label)
            {
                label.ForeColor = TextColor;
            }
            else if (control is Panel panel)
            {
                panel.BackColor = PanelBackColor;
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.BackColor = PanelBackColor;
                comboBox.ForeColor = TextColor;
            }
            else if (control is CheckBox checkBox)
            {
                checkBox.ForeColor = TextColor;
            }

            // Recursively apply to child controls
            foreach (Control childControl in control.Controls)
            {
                ApplyThemeToControl(childControl);
            }
        }

    }

}

