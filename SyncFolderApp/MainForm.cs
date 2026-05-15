using System;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace SyncFolderApp
{
    public partial class MainForm : Form
    {
        private readonly MobileSyncServer mobileServer = new MobileSyncServer();

        public MainForm()
        {
            InitializeComponent();
        }
        // Add this property to the Settings class definition
        public int SyncInterval { get; set; }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Load saved settings
            txtFolderPath.Text = Properties.Settings.Default.FolderPath;
            txtUsbPath.Text = Properties.Settings.Default.UsbPath;
            txtFtpAddress.Text = Properties.Settings.Default.FtpAddress;
            txtFtpPort.Text = Properties.Settings.Default.FtpPort;
            txtFtpUsername.Text = Properties.Settings.Default.FtpUsername;
            txtFtpPassword.Text = Properties.Settings.Default.FtpPassword;
            txtMobilePort.Text = string.IsNullOrEmpty(Properties.Settings.Default.MobileSyncPort)
                ? "8080"
                : Properties.Settings.Default.MobileSyncPort;
            txtMobileToken.Text = Properties.Settings.Default.MobileSyncToken;
            cmbSyncInterval.SelectedIndex = Properties.Settings.Default.SyncInterval != -1
                ? Properties.Settings.Default.SyncInterval
                : 0; // Default to "1 Hour"

            mobileServer.Log += OnMobileServerLog;

            // Set up auto-sync timer
            timerAutoSync.Interval = GetIntervalInMilliseconds(cmbSyncInterval.SelectedIndex);
            timerAutoSync.Tick += TimerAutoSync_Tick;
            timerAutoSync.Start();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            mobileServer.Dispose();
        }

        private void btnFolderPathBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtFolderPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnUsbPathBrowse_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                txtUsbPath.Text = folderBrowserDialog.SelectedPath;
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            // Save settings
            Properties.Settings.Default.FolderPath = txtFolderPath.Text;
            Properties.Settings.Default.UsbPath = txtUsbPath.Text;
            Properties.Settings.Default.FtpAddress = txtFtpAddress.Text;
            Properties.Settings.Default.FtpPort = txtFtpPort.Text;
            Properties.Settings.Default.FtpUsername = txtFtpUsername.Text;
            Properties.Settings.Default.FtpPassword = txtFtpPassword.Text;
            Properties.Settings.Default.MobileSyncPort = txtMobilePort.Text;
            Properties.Settings.Default.MobileSyncToken = txtMobileToken.Text;
            Properties.Settings.Default.SyncInterval = cmbSyncInterval.SelectedIndex;
            Properties.Settings.Default.Save();

            // Update timer interval
            timerAutoSync.Interval = GetIntervalInMilliseconds(cmbSyncInterval.SelectedIndex);

            lblStatus.Text = "Settings saved successfully!";
        }

        private void btnSyncNow_Click(object sender, EventArgs e)
        {
            SyncFiles();
        }

        private void TimerAutoSync_Tick(object sender, EventArgs e)
        {
            SyncFiles();
        }

        private void SyncFiles()
        {
            lblStatus.Text = "Syncing files...";
            string folderPath = txtFolderPath.Text;
            string usbPath = txtUsbPath.Text;
            string ftpAddress = txtFtpAddress.Text;
            string ftpPort = txtFtpPort.Text;
            string ftpUsername = txtFtpUsername.Text;
            string ftpPassword = txtFtpPassword.Text;

            if (string.IsNullOrEmpty(folderPath) || string.IsNullOrEmpty(usbPath) || string.IsNullOrEmpty(ftpAddress))
            {
                lblStatus.Text = "Error: Please configure all required settings.";
                return;
            }

            try
            {
                // Sync to USB
                foreach (string file in Directory.GetFiles(folderPath))
                {
                    string destFile = Path.Combine(usbPath, Path.GetFileName(file));
                    File.Copy(file, destFile, overwrite: true);
                }

                // Sync to FTP
                foreach (string file in Directory.GetFiles(folderPath))
                {
                    string ftpUri = string.IsNullOrEmpty(ftpPort)
                        ? $"{ftpAddress}/{Path.GetFileName(file)}"
                        : $"{ftpAddress}:{ftpPort}/{Path.GetFileName(file)}";

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpUri);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

                    using (FileStream fileStream = File.OpenRead(file))
                    using (Stream requestStream = request.GetRequestStream())
                    {
                        fileStream.CopyTo(requestStream);
                    }
                }

                lblStatus.Text = "Files synced successfully!";
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error during sync: {ex.Message}";
            }
        }

        private void btnMobileServerToggle_Click(object sender, EventArgs e)
        {
            if (mobileServer.IsRunning)
            {
                mobileServer.Stop();
                btnMobileServerToggle.Text = "Start Mobile Server";
                lblMobileStatus.Text = "Mobile sync: stopped";
                return;
            }

            if (!int.TryParse(txtMobilePort.Text, out int port))
            {
                lblMobileStatus.Text = "Mobile sync: invalid port";
                return;
            }

            try
            {
                mobileServer.Start(txtFolderPath.Text, port, txtMobileToken.Text);
                btnMobileServerToggle.Text = "Stop Mobile Server";
                lblMobileStatus.Text = $"Mobile sync: listening on port {port}";
            }
            catch (Exception ex)
            {
                // HttpListener on Windows often requires the URL ACL or admin elevation
                // for "+:port"; surface the error so the user can react.
                lblMobileStatus.Text = $"Mobile sync error: {ex.Message}";
            }
        }

        private void OnMobileServerLog(string message)
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(new Action(() => lblMobileStatus.Text = $"Mobile sync: {message}"));
        }

        private int GetIntervalInMilliseconds(int selectedIndex)
        {
            switch (selectedIndex)
            {
                case 0: return 3600000; // 1 hour
                case 1: return 21600000; // 6 hours
                case 2: return 43200000; // 12 hours
                default: return 3600000; // Default to 1 hour
            }
        }
    }
}