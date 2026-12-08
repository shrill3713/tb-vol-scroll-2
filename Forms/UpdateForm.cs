using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using tb_vol_scroll.Classes;
using tb_vol_scroll.Classes.ControlsEx;
using tb_vol_scroll.Classes.Handlers;

namespace tb_vol_scroll.Forms
{
    public partial class UpdateForm : Form
    {
        private string downloadText = "Checking for updates...";

        public UpdateForm()
        {
            InitializeComponent();
            Localization.PrepareDialog(this);
            Localization.Register(this, ApplyLanguage);
            new FormShadowEx().ApplyShadows(this);
            CurrentVersionValueLabel.Text = Application.ProductVersion;
        }

        private void RefreshDownloadText()
        {
            DownloadButton.Text = Localization.Get(downloadText);
        }

        private async void UpdateForm_Shown(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.FixedDialog;
            await CheckForUpdates();
        }

        private void UpdateForm_Deactivate(object sender, EventArgs e) { }

        private async Task CheckForUpdates()
        {
            DownloadButton.Enabled = false;
            var result = await UpdateHandler.CheckForUpdates();
            if (IsDisposed || Disposing) return;
            LatestVersionValueLabel.Text = result.LatestVersion ?? "—";
            LatestVersionValueLabel.ImageAlign = ContentAlignment.MiddleRight;
            switch (result.Status)
            {
                case UpdateStatus.Available:
                    downloadText = "Download manually";
                    DownloadButton.Enabled = true;
                    LatestVersionValueLabel.Image = Properties.Resources.exclamation;
                    break;
                case UpdateStatus.Current:
                    downloadText = "No update available";
                    LatestVersionValueLabel.Image = Properties.Resources.success;
                    break;
                case UpdateStatus.NoReleases:
                    downloadText = "No stable release yet";
                    break;
                default:
                    downloadText = "Checking for updates failed";
                    LatestVersionValueLabel.Image = Properties.Resources.error;
                    break;
            }
            RefreshDownloadText();
        }

        private void OpenReleases()
        {
            try
            {
                Process.Start(new ProcessStartInfo(UpdateHandler.ReleasesUrl) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
            {
                MessageBox.Show(this, Localization.Get("Could not open the release page."),
                    "tb-vol-scroll-2", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void DownloadButton_Click(object sender, EventArgs e) { OpenReleases(); }
        private void ViewReleasesLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e) { OpenReleases(); }
    }
}
