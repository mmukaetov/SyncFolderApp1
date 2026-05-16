namespace SyncFolderApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Dispose resources.
        /// </summary>
        /// <param name="disposing"></param>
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
        /// Initialize components for the form.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.txtUsbPath = new System.Windows.Forms.TextBox();
            this.txtFtpAddress = new System.Windows.Forms.TextBox();
            this.txtFtpPort = new System.Windows.Forms.TextBox();
            this.txtFtpUsername = new System.Windows.Forms.TextBox();
            this.txtFtpPassword = new System.Windows.Forms.TextBox();
            this.cmbSyncInterval = new System.Windows.Forms.ComboBox();
            this.btnFolderPathBrowse = new System.Windows.Forms.Button();
            this.btnUsbPathBrowse = new System.Windows.Forms.Button();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.btnSyncNow = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.timerAutoSync = new System.Windows.Forms.Timer();
            this.grpMobileSync = new System.Windows.Forms.GroupBox();
            this.txtMobilePort = new System.Windows.Forms.TextBox();
            this.txtMobileToken = new System.Windows.Forms.TextBox();
            this.btnMobileServerToggle = new System.Windows.Forms.Button();
            this.lblMobileStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.Location = new System.Drawing.Point(20, 30);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.Size = new System.Drawing.Size(300, 20);
            this.txtFolderPath.TabIndex = 0;
            this.txtFolderPath.PlaceholderText = "Folder Path";
            // 
            // btnFolderPathBrowse
            // 
            this.btnFolderPathBrowse.Location = new System.Drawing.Point(330, 30);
            this.btnFolderPathBrowse.Name = "btnFolderPathBrowse";
            this.btnFolderPathBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnFolderPathBrowse.TabIndex = 1;
            this.btnFolderPathBrowse.Text = "Browse...";
            this.btnFolderPathBrowse.UseVisualStyleBackColor = true;
            this.btnFolderPathBrowse.Click += new System.EventHandler(this.btnFolderPathBrowse_Click);
            // 
            // txtUsbPath
            // 
            this.txtUsbPath.Location = new System.Drawing.Point(20, 70);
            this.txtUsbPath.Name = "txtUsbPath";
            this.txtUsbPath.Size = new System.Drawing.Size(300, 20);
            this.txtUsbPath.TabIndex = 2;
            this.txtUsbPath.PlaceholderText = "USB Path";
            // 
            // btnUsbPathBrowse
            // 
            this.btnUsbPathBrowse.Location = new System.Drawing.Point(330, 70);
            this.btnUsbPathBrowse.Name = "btnUsbPathBrowse";
            this.btnUsbPathBrowse.Size = new System.Drawing.Size(75, 23);
            this.btnUsbPathBrowse.TabIndex = 3;
            this.btnUsbPathBrowse.Text = "Browse...";
            this.btnUsbPathBrowse.UseVisualStyleBackColor = true;
            this.btnUsbPathBrowse.Click += new System.EventHandler(this.btnUsbPathBrowse_Click);
            // 
            // txtFtpAddress
            // 
            this.txtFtpAddress.Location = new System.Drawing.Point(20, 110);
            this.txtFtpAddress.Name = "txtFtpAddress";
            this.txtFtpAddress.Size = new System.Drawing.Size(300, 20);
            this.txtFtpAddress.TabIndex = 4;
            this.txtFtpAddress.PlaceholderText = "FTP Address";
            // 
            // txtFtpPort
            // 
            this.txtFtpPort.Location = new System.Drawing.Point(330, 110);
            this.txtFtpPort.Name = "txtFtpPort";
            this.txtFtpPort.Size = new System.Drawing.Size(75, 20);
            this.txtFtpPort.TabIndex = 5;
            this.txtFtpPort.PlaceholderText = "Port (Optional)";
            // 
            // txtFtpUsername
            // 
            this.txtFtpUsername.Location = new System.Drawing.Point(20, 150);
            this.txtFtpUsername.Name = "txtFtpUsername";
            this.txtFtpUsername.Size = new System.Drawing.Size(300, 20);
            this.txtFtpUsername.TabIndex = 6;
            this.txtFtpUsername.PlaceholderText = "FTP Username";
            // 
            // txtFtpPassword
            // 
            this.txtFtpPassword.Location = new System.Drawing.Point(20, 190);
            this.txtFtpPassword.Name = "txtFtpPassword";
            this.txtFtpPassword.PasswordChar = '*';
            this.txtFtpPassword.Size = new System.Drawing.Size(300, 20);
            this.txtFtpPassword.TabIndex = 7;
            this.txtFtpPassword.PlaceholderText = "FTP Password";
            // 
            // cmbSyncInterval
            // 
            this.cmbSyncInterval.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSyncInterval.FormattingEnabled = true;
            this.cmbSyncInterval.Items.AddRange(new object[] {
            "1 Hour",
            "6 Hours",
            "12 Hours"});
            this.cmbSyncInterval.Location = new System.Drawing.Point(20, 230);
            this.cmbSyncInterval.Name = "cmbSyncInterval";
            this.cmbSyncInterval.Size = new System.Drawing.Size(300, 21);
            this.cmbSyncInterval.TabIndex = 8;
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.Location = new System.Drawing.Point(20, 270);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(100, 23);
            this.btnSaveSettings.TabIndex = 9;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = true;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // btnSyncNow
            // 
            this.btnSyncNow.Location = new System.Drawing.Point(140, 270);
            this.btnSyncNow.Name = "btnSyncNow";
            this.btnSyncNow.Size = new System.Drawing.Size(100, 23);
            this.btnSyncNow.TabIndex = 10;
            this.btnSyncNow.Text = "Sync Now";
            this.btnSyncNow.UseVisualStyleBackColor = true;
            this.btnSyncNow.Click += new System.EventHandler(this.btnSyncNow_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 310);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(73, 13);
            this.lblStatus.TabIndex = 11;
            this.lblStatus.Text = "Status: Ready";
            //
            // grpMobileSync
            //
            this.grpMobileSync.Location = new System.Drawing.Point(20, 340);
            this.grpMobileSync.Name = "grpMobileSync";
            this.grpMobileSync.Size = new System.Drawing.Size(400, 140);
            this.grpMobileSync.TabIndex = 12;
            this.grpMobileSync.TabStop = false;
            this.grpMobileSync.Text = "Mobile Sync (HTTP server)";
            //
            // txtMobilePort
            //
            this.txtMobilePort.Location = new System.Drawing.Point(15, 30);
            this.txtMobilePort.Name = "txtMobilePort";
            this.txtMobilePort.Size = new System.Drawing.Size(100, 20);
            this.txtMobilePort.TabIndex = 0;
            this.txtMobilePort.PlaceholderText = "Port (e.g. 8080)";
            this.grpMobileSync.Controls.Add(this.txtMobilePort);
            //
            // txtMobileToken
            //
            this.txtMobileToken.Location = new System.Drawing.Point(125, 30);
            this.txtMobileToken.Name = "txtMobileToken";
            this.txtMobileToken.Size = new System.Drawing.Size(255, 20);
            this.txtMobileToken.TabIndex = 1;
            this.txtMobileToken.PlaceholderText = "Auth token";
            this.grpMobileSync.Controls.Add(this.txtMobileToken);
            //
            // btnMobileServerToggle
            //
            this.btnMobileServerToggle.Location = new System.Drawing.Point(15, 65);
            this.btnMobileServerToggle.Name = "btnMobileServerToggle";
            this.btnMobileServerToggle.Size = new System.Drawing.Size(140, 25);
            this.btnMobileServerToggle.TabIndex = 2;
            this.btnMobileServerToggle.Text = "Start Mobile Server";
            this.btnMobileServerToggle.UseVisualStyleBackColor = true;
            this.btnMobileServerToggle.Click += new System.EventHandler(this.btnMobileServerToggle_Click);
            this.grpMobileSync.Controls.Add(this.btnMobileServerToggle);
            //
            // lblMobileStatus
            //
            this.lblMobileStatus.AutoSize = false;
            this.lblMobileStatus.Location = new System.Drawing.Point(15, 100);
            this.lblMobileStatus.Name = "lblMobileStatus";
            this.lblMobileStatus.Size = new System.Drawing.Size(370, 30);
            this.lblMobileStatus.TabIndex = 3;
            this.lblMobileStatus.Text = "Mobile sync: stopped";
            this.grpMobileSync.Controls.Add(this.lblMobileStatus);
            //
            // MainForm
            //
            this.ClientSize = new System.Drawing.Size(450, 500);
            this.Controls.Add(this.txtFolderPath);
            this.Controls.Add(this.btnFolderPathBrowse);
            this.Controls.Add(this.txtUsbPath);
            this.Controls.Add(this.btnUsbPathBrowse);
            this.Controls.Add(this.txtFtpAddress);
            this.Controls.Add(this.txtFtpPort);
            this.Controls.Add(this.txtFtpUsername);
            this.Controls.Add(this.txtFtpPassword);
            this.Controls.Add(this.cmbSyncInterval);
            this.Controls.Add(this.btnSaveSettings);
            this.Controls.Add(this.btnSyncNow);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.grpMobileSync);
            this.Name = "MainForm";
            this.Text = "Sync Folder App";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Button btnFolderPathBrowse;
        private System.Windows.Forms.TextBox txtUsbPath;
        private System.Windows.Forms.Button btnUsbPathBrowse;
        private System.Windows.Forms.TextBox txtFtpAddress;
        private System.Windows.Forms.TextBox txtFtpPort;
        private System.Windows.Forms.TextBox txtFtpUsername;
        private System.Windows.Forms.TextBox txtFtpPassword;
        private System.Windows.Forms.ComboBox cmbSyncInterval;
        private System.Windows.Forms.Button btnSaveSettings;
        private System.Windows.Forms.Button btnSyncNow;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.Timer timerAutoSync;
        private System.Windows.Forms.GroupBox grpMobileSync;
        private System.Windows.Forms.TextBox txtMobilePort;
        private System.Windows.Forms.TextBox txtMobileToken;
        private System.Windows.Forms.Button btnMobileServerToggle;
        private System.Windows.Forms.Label lblMobileStatus;
    }
}