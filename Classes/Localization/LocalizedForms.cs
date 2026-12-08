// UI bindings are kept separate from the WinForms designer files.
using tb_vol_scroll.Classes;

namespace tb_vol_scroll.Forms
{
    public partial class UpdateForm
    {
        private void ApplyLanguage()
        {
            this.ViewReleasesLinkLabel.Text = Localization.Get("View releases");
            RefreshDownloadText();
            this.CurrentVersionLabel.Text = Localization.Get("Current version:");
            this.LatestVersionLabel.Text = Localization.Get("Latest version:");
            this.Text = Localization.Get("Update") + " (tb-vol-scroll-2 — Multilingual)";
        }
    }
}

namespace tb_vol_scroll.Forms
{
    public partial class AudioPlaybackDevicesForm
    {
        private void ApplyLanguage()
        {
            this.RefreshButton.Text = Localization.Get("Refresh");
            this.MakeDefaultButton.Text = Localization.Get("Make default");
            this.NameColumn.Text = Localization.Get("Name");
            this.VolumeColumn.Text = Localization.Get("Volume");
            this.IsDefaultColumn.Text = Localization.Get("Default");
            this.MutedColumn.Text = Localization.Get("Muted");
            this.Text = Localization.Get("Audio Playback Devices") + " (tb-vol-scroll-2 — Multilingual)";
            FitDeviceColumns();
            foreach (System.Windows.Forms.ListViewItem item in DevicesListView.Items)
            {
                var device = item.Tag as AudioSwitcher.AudioApi.CoreAudio.CoreAudioDevice;
                if (device == null || item.SubItems.Count < 4) continue;
                item.SubItems[2].Text = Localization.Get(device.IsDefaultDevice ? "Yes" : "No");
                item.SubItems[3].Text = Localization.Get(device.IsMuted ? "Yes" : "No");
            }
        }
    }
}

namespace tb_vol_scroll
{
    public partial class MainForm
    {
        private void ApplyLanguage()
        {
            this.AudioPlaybackDevicesMenuItem.Text = Localization.Get("Audio Playback Devices");
            this.SystemVolumeMixerMenuItem.Text = Localization.Get("System Volume Mixer");
            this.VolumeSliderControlMenuItem.Text = Localization.Get("Volume Slider Control");
            this.OptionsMenuItem.Text = Localization.Get("Options");
            this.ConfigurationMenuItem.Text = Localization.Get("Configuration");
            this.CheckForUpdatesMenuItem.Text = Localization.Get("Check For Updates");
            this.OpenCurrentDirectoryMenuItem.Text = Localization.Get("Open Current Directory");
            this.OpenStartupDirectoryMenuItem.Text = Localization.Get("Open Startup Directory");
            this.RestartNormalMenuItem.Text = Localization.Get("Restart");
            this.RestartAdministratorMenuItem.Text = Localization.Get("Restart (Administrator)");
            this.ExitMenuItem.Text = Localization.Get("Exit");
            if (Globals.AudioHandler == null)
                this.TrayNotifyIcon.Text = Localization.Get("Loading...");
            else
                SetAppAppearances(Globals.AudioAvailable
                    ? Classes.Helpers.Enums.ActionTriggerType.InternalEvent
                    : Classes.Helpers.Enums.ActionTriggerType.AudioDisabled);
        }
    }
}

namespace tb_vol_scroll.Forms
{
    public partial class VolumeSliderControlForm
    {
        private void ApplyLanguage()
        {
            this.AudioDeviceNameLabel.Text = Localization.Get("Audio Device");
            this.VolumeLabel.Text = Localization.Get("Volume");
            this.Text = Localization.Get("Volume Slider Control") + " (tb-vol-scroll-2 — Multilingual)";
            VolumeSliderTooltip.SetToolTip(AudioDevicePictureBox, Localization.Get("Click to toggle mute"));
            int right = VolumeLabel.Right;
            VolumeLabel.Width = System.Math.Max(52, System.Windows.Forms.TextRenderer.MeasureText(
                Localization.Get("Muted"), VolumeLabel.Font).Width + 8);
            VolumeLabel.Left = right - VolumeLabel.Width;
            AudioDeviceNameLabel.Width = System.Math.Max(20, VolumeLabel.Left - AudioDeviceNameLabel.Left - 8);
            UpdateDeviceState();
        }
    }
}

namespace tb_vol_scroll.Forms
{
    public partial class FontDialogForm
    {
        private void ApplyLanguage()
        {
            this.FontLabel.Text = Localization.Get("Font:");
            this.SizeLabel.Text = Localization.Get("Size:");
            this.FontBoldCheckBox.Text = Localization.Get("Bold");
            this.FontItalicCheckBox.Text = Localization.Get("Italic");
            this.FontStrikeoutCheckBox.Text = Localization.Get("Strikeout");
            this.SaveButton.Text = Localization.Get("Save");
            this.PreviewLabel.Text = Localization.Get("Preview:");
            this.CancelDialogButton.Text = Localization.Get("Cancel");
            this.PreviewTextLabel.Text = Localization.Get("ABCDEFGHIJKLMNOPQRSTUVWXYZ\r\n1234567890 %");
            this.Text = Localization.Get("Select Font") + " (tb-vol-scroll-2 — Multilingual)";
        }
    }
}

namespace tb_vol_scroll.Forms
{
    public partial class ConfigurationForm
    {
        private void ApplyLanguage()
        {
            isApplyingLanguage = true;
            try
            {
                this.ApplyConfigurationButton.Text = Localization.Get("Apply");
                this.RestoreDefaultsButton.Text = Localization.Get("Restore defaults");
                this.BehaviorTabPage.Text = Localization.Get("Behavior");
                this.BehaviorGeneralGroupBox.Text = Localization.Get("General");
                this.SetVolumeStepLabel.Text = Localization.Get("Normal volume scroll step:");
                this.AutoHideTimeOutLabel.Text = Localization.Get("Auto-hide status bar after:");
                this.ThresholdLabel.Text = Localization.Get("Precise volume scroll threshold:");
                this.PreciseVolumeThresholdLabel.Text = Localization.Get("Percent");
                this.AutoHideTimeOutMillisecondsLabel.Text = Localization.Get("Milliseconds");
                this.NormalVolumePercentLabel.Text = Localization.Get("Percent");
                this.BehaviorHotkeysGroupBox.Text = Localization.Get("Hotkeys");
                this.CtrlHotkeyCheckBox.Text = Localization.Get("Mute and unmute active audio playback device when holding down the CTRL key");
                this.AltHotkeyCheckBox.Text = Localization.Get("Manually activate precise volume scroll mode when holding down the ALT key");
                this.ShiftHotkeyCheckBox.Text = Localization.Get("Switch between available audio playback devices when holding down the SHIFT key");
                this.BehaviorMiscGroupBox.Text = Localization.Get("Misc.");
                this.IgnoreTaskbarVisibilityCheckBox.Text = Localization.Get("Always handle scroll actions regardless of the taskbar being visible or not");
                this.InvertScrollingDirectionCheckBox.Text = Localization.Get("Invert scrolling direction for scroll actions");
                this.AutoRetryAdminCheckBox.Text = Localization.Get("Request Administrator permissions on startup");
                this.AppearanceTabPage.Text = Localization.Get("Appearance");
                this.AppearanceTrayIconGroupBox.Text = Localization.Get("Tray Icon");
                this.TrayIconTextRenderingHintingDescriptionLabel.Text = Localization.Get("Uses the default hinting");
                this.TrayIconAlignmentLabel.Text = Localization.Get("Tray icon alignment:\r\n");
                this.TrayIconPaddingPixelsLabel.Text = Localization.Get("Pixels (width x height)");
                this.TrayIconOverrideAutoSettingsCheckBox.Text = Localization.Get("Override the automatic tray icon settings");
                this.TrayIconPreviewFontStyleButton.Text = Localization.Get("Preview");
                this.TrayIconSelectFontStyleButton.Text = Localization.Get("Select...");
                this.TrayIconFontStyleLabel.Text = Localization.Get("Tray icon font:");
                this.TrayIconTextRenderingHintingLabel.Text = Localization.Get("Tray icon hinting:");
                this.TrayIconSizesPixelsLabel.Text = Localization.Get("Pixels (width x height)");
                this.TrayIconSizeLabel.Text = Localization.Get("Tray icon size:\r\n");
                this.AppearanceStatusBarGoupBox.Text = Localization.Get("Status Bar");
                this.DisplayStatusBarScrollActionsCheckBox.Text = Localization.Get("Display the status bar while performing a scroll action");
                this.StatusBarPaddingPixelsLabel.Text = Localization.Get("Pixels (width x height)");
                this.StatusBarPaddingLabel.Text = Localization.Get("Status bar padding:\r\n");
                this.StatusBarOpacityLabel.Text = Localization.Get("Status bar opacity:");
                this.StatusBarPreviewFontStyleButton.Text = Localization.Get("Preview");
                this.StatusBarSelectFontStyleButton.Text = Localization.Get("Select...");
                this.StatusBarFontStyleLabel.Text = Localization.Get("Status bar font:");
                this.AppearanceColorsGroupBox.Text = Localization.Get("Colors");
                this.StatusBarTextColorLabel.Text = Localization.Get("Status bar text color:");
                this.StatusBarTextColorGradientCheckBox.Text = Localization.Get("Gradient");
                this.StatusBarTextColorSolidCheckBox.Text = Localization.Get("Solid...");
                this.TrayIconColorLabel.Text = Localization.Get("Tray icon color:");
                this.TrayIconTextColorGradientCheckBox.Text = Localization.Get("Gradient");
                this.TrayIconTextColorSolidCheckBox.Text = Localization.Get("Solid...");
                this.StatusBarColorLabel.Text = Localization.Get("Status bar color:");
                this.StatusBarColorGradientCheckBox.Text = Localization.Get("Gradient");
                this.StatusBarColorSolidCheckBox.Text = Localization.Get("Solid...");
                this.Text = Localization.Get("Configuration") + " (tb-vol-scroll-2 — Multilingual)";
                languageTab.Text = Localization.Get("Language");
                languageLabel.Text = Localization.Get("Interface language:");
                languageHelp.Text = Localization.Get("Choose a language, then click Apply. Missing translations use English.");
                int hinting = TrayIconTextRenderingHintingComboBox.SelectedIndex;
                TrayIconTextRenderingHintingComboBox.Items.Clear();
                TrayIconTextRenderingHintingComboBox.Items.AddRange(new object[] { Localization.Get("System Default"), Localization.Get("ClearType"), Localization.Get("Anti-Alias"), Localization.Get("Single Bit Per Pixel") });
                TrayIconTextRenderingHintingComboBox.SelectedIndex = hinting;
                TrayIconHintingComboBox_SelectedIndexChanged(null, System.EventArgs.Empty);
            }
            finally
            {
                isApplyingLanguage = false;
            }
        }
    }
}

namespace tb_vol_scroll.Classes.ControlsEx
{
    public partial class FontList
    {
        private void ApplyLanguage()
        {
            this.FontColumnHeader.Text = Localization.Get("Font");
        }
    }
}
