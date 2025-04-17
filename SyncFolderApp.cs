using System;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace SyncFolderApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSync_Click(object sender, EventArgs e)
        {
            string folderPath = txtFolderPath.Text;
            string ftpAddress = txtFtpAddress.Text;
            string ftpUsername = txtFtpUsername.Text;
            string ftpPassword = txtFtpPassword.Text;
            string usbPath = txtUsbPath.Text;

            if (Directory.Exists(folderPath))
            {
                // Sync to FTP
                try
                {
                    foreach (string filePath in Directory.GetFiles(folderPath))
                    {
                        string fileName = Path.GetFileName(filePath);
                        string ftpFullPath = $"{ftpAddress}/{fileName}";

                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpFullPath);
                        request.Method = WebRequestMethods.Ftp.UploadFile;
                        request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

                        using (FileStream fileStream = File.OpenRead(filePath))
                        using (Stream requestStream = request.GetRequestStream())
                        {
                            fileStream.CopyTo(requestStream);
                        }
                    }

                    MessageBox.Show("Files synced to FTP successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error syncing to FTP: {ex.Message}");
                }

                // Sync to USB
                try
                {
                    if (Directory.Exists(usbPath))
                    {
                        foreach (string filePath in Directory.GetFiles(folderPath))
                        {
                            string fileName = Path.GetFileName(filePath);
                            string destinationPath = Path.Combine(usbPath, fileName);
                            File.Copy(filePath, destinationPath, true);
                        }

                        MessageBox.Show("Files synced to USB successfully.");
                    }
                    else
                    {
                        MessageBox.Show("USB path does not exist.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error syncing to USB: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Folder path does not exist.");
            }
        }

        private void btnSaveSettings_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.FolderPath = txtFolderPath.Text;
            Properties.Settings.Default.FtpAddress = txtFtpAddress.Text;
            Properties.Settings.Default.FtpUsername = txtFtpUsername.Text;
            Properties.Settings.Default.FtpPassword = txtFtpPassword.Text;
            Properties.Settings.Default.UsbPath = txtUsbPath.Text;
            Properties.Settings.Default.Save();

            MessageBox.Show("Settings saved successfully.");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            txtFolderPath.Text = Properties.Settings.Default.FolderPath;
            txtFtpAddress.Text = Properties.Settings.Default.FtpAddress;
            txtFtpUsername.Text = Properties.Settings.Default.FtpUsername;
            txtFtpPassword.Text = Properties.Settings.Default.FtpPassword;
            txtUsbPath.Text = Properties.Settings.Default.UsbPath;
        }
    }
}