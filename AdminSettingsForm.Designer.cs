namespace HotelManagementSystem
{
    partial class AdminSettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabSystemPrices = new System.Windows.Forms.TabPage();
            this.tabHotelDetails = new System.Windows.Forms.TabPage();
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(15);
            this.pnlHeader.Size = new System.Drawing.Size(1234, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(15, 15);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeaderTitle.Size = new System.Drawing.Size(1204, 30);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "لوحة التحكم الإدارية - إعدادات النظام وقاعدة البيانات  ⚙️";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabSystemPrices);
            this.tabControl.Controls.Add(this.tabHotelDetails);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(12, 6);
            this.tabControl.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl.RightToLeftLayout = true;
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1234, 651);
            this.tabControl.TabIndex = 1;
            // 
            // tabSystemPrices
            // 
            this.tabSystemPrices.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabSystemPrices.Location = new System.Drawing.Point(4, 29);
            this.tabSystemPrices.Name = "tabSystemPrices";
            this.tabSystemPrices.Size = new System.Drawing.Size(1226, 618);
            this.tabSystemPrices.TabIndex = 0;
            this.tabSystemPrices.Text = "💵 أسعار الغرف والنظام";
            // 
            // tabHotelDetails
            // 
            this.tabHotelDetails.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabHotelDetails.Location = new System.Drawing.Point(4, 29);
            this.tabHotelDetails.Name = "tabHotelDetails";
            this.tabHotelDetails.Size = new System.Drawing.Size(1226, 618);
            this.tabHotelDetails.TabIndex = 1;
            this.tabHotelDetails.Text = "🏨 بيانات الفندق والفواتير";
            // 
            // AdminSettingsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1234, 711);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "AdminSettingsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "شاشة إعدادات مدير النظام";
            this.pnlHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // Form elements
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabSystemPrices;
        private System.Windows.Forms.TabPage tabBackupSecurity;
        private System.Windows.Forms.TabPage tabHotelDetails;

        // Tab 1 controls
        private System.Windows.Forms.Button btnOpenUsers;
        private System.Windows.Forms.Button btnOpenServices;
        private System.Windows.Forms.NumericUpDown numSinglePrice;
        private System.Windows.Forms.NumericUpDown numDoublePrice;
        private System.Windows.Forms.NumericUpDown numSuitePrice;
        private System.Windows.Forms.Button btnSaveRoomPrices;

        // Tab 2 controls
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.Button btnRestore;

        // Tab 3 controls
        private System.Windows.Forms.TextBox txtHotelName;
        private System.Windows.Forms.TextBox txtHotelAddress;
        private System.Windows.Forms.TextBox txtHotelPhone;
        private System.Windows.Forms.TextBox txtHotelEmail;
        private System.Windows.Forms.Button btnSaveHotelDetails;
    }
}
