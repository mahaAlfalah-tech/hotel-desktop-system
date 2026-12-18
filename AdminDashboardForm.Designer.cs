namespace HotelManagementSystem
{
    partial class AdminDashboardForm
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
            this.pnlParentScroll = new System.Windows.Forms.Panel();
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderDate = new System.Windows.Forms.Label();
            this.pnlParentScroll.SuspendLayout();
            this.pnlTopBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlParentScroll
            // 
            this.pnlParentScroll.AutoScroll = true;
            this.pnlParentScroll.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.pnlParentScroll.Controls.Add(this.pnlTopBar);
            this.pnlParentScroll.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlParentScroll.Location = new System.Drawing.Point(0, 0);
            this.pnlParentScroll.Name = "pnlParentScroll";
            this.pnlParentScroll.Size = new System.Drawing.Size(1234, 811);
            this.pnlParentScroll.TabIndex = 0;
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.White;
            this.pnlTopBar.Controls.Add(this.lblHeaderDate);
            this.pnlTopBar.Controls.Add(this.lblHeaderTitle);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.pnlTopBar.Size = new System.Drawing.Size(1234, 64);
            this.pnlTopBar.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderTitle.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHeaderTitle.Location = new System.Drawing.Point(914, 6);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeaderTitle.Size = new System.Drawing.Size(300, 32);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "لوحة التحكم - فندق السرايا";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderDate
            // 
            this.lblHeaderDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeaderDate.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.lblHeaderDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblHeaderDate.Location = new System.Drawing.Point(914, 40);
            this.lblHeaderDate.Name = "lblHeaderDate";
            this.lblHeaderDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeaderDate.Size = new System.Drawing.Size(300, 24);
            this.lblHeaderDate.TabIndex = 1;
            this.lblHeaderDate.Text = "لوحة الإدارة التنفيذية";
            this.lblHeaderDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // AdminDashboardForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1234, 811);
            this.Controls.Add(this.pnlParentScroll);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "AdminDashboardForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "لوحة التحكم الرئيسية للمدير";
            this.pnlParentScroll.ResumeLayout(false);
            this.pnlTopBar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // Form elements
        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderDate;
        private System.Windows.Forms.Button btnNotifications;
        private System.Windows.Forms.Button btnFinancialReport;
        private System.Windows.Forms.Panel pnlProfile;
        private System.Windows.Forms.Label lblProfileText;

        // KPI panels
        private System.Windows.Forms.TableLayoutPanel pnlKpis;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Panel cardOccupied;
        private System.Windows.Forms.Panel cardBookings;
        private System.Windows.Forms.Panel cardMaintenance;

        // KPI labels
        private System.Windows.Forms.Label lblRevValue;
        private System.Windows.Forms.Label lblOccValue;
        private System.Windows.Forms.Label lblBookingsValue;
        private System.Windows.Forms.Label lblMaintValue;

        // Main body split layout
        private System.Windows.Forms.Panel pnlParentScroll;
        private System.Windows.Forms.TableLayoutPanel pnlBodyLayout;
        private System.Windows.Forms.Panel pnlRoomMatrixContainer;
        private System.Windows.Forms.FlowLayoutPanel flpRoomRows;
        private System.Windows.Forms.TableLayoutPanel pnlBottomGrids;

        // Bottom widgets
        private System.Windows.Forms.DataGridView dgvTodayBookings;
        private System.Windows.Forms.DataGridView dgvActiveMaint;

        private System.Windows.Forms.Timer tmrDateTime;
    }
}
