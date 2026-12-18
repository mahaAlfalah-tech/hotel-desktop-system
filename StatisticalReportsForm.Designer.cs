namespace HotelManagementSystem
{
    partial class StatisticalReportsForm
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
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlFilterBar = new System.Windows.Forms.Panel();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabRevenue = new System.Windows.Forms.TabPage();
            this.tabOccupancy = new System.Windows.Forms.TabPage();
            this.tabGuests = new System.Windows.Forms.TabPage();
            this.tabServices = new System.Windows.Forms.TabPage();
            this.tabMaintenance = new System.Windows.Forms.TabPage();
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(15);
            this.pnlHeader.Size = new System.Drawing.Size(1234, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeader.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(15, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblHeader.Size = new System.Drawing.Size(1204, 30);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "التقارير الإدارية - تحليل الإيرادات والإشغال والنزلاء  📊";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlFilterBar
            // 
            this.pnlFilterBar.BackColor = System.Drawing.Color.White;
            this.pnlFilterBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilterBar.Location = new System.Drawing.Point(0, 60);
            this.pnlFilterBar.Name = "pnlFilterBar";
            this.pnlFilterBar.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlFilterBar.Size = new System.Drawing.Size(1234, 65);
            this.pnlFilterBar.TabIndex = 1;
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabRevenue);
            this.tabControl.Controls.Add(this.tabOccupancy);
            this.tabControl.Controls.Add(this.tabGuests);
            this.tabControl.Controls.Add(this.tabServices);
            this.tabControl.Controls.Add(this.tabMaintenance);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 125);
            this.tabControl.Name = "tabControl";
            this.tabControl.Padding = new System.Drawing.Point(12, 6);
            this.tabControl.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabControl.RightToLeftLayout = true;
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1234, 586);
            this.tabControl.TabIndex = 2;
            // 
            // tabRevenue
            // 
            this.tabRevenue.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabRevenue.Location = new System.Drawing.Point(4, 29);
            this.tabRevenue.Name = "tabRevenue";
            this.tabRevenue.Size = new System.Drawing.Size(1226, 553);
            this.tabRevenue.TabIndex = 0;
            this.tabRevenue.Text = "💵 تقارير الإيرادات";
            // 
            // tabOccupancy
            // 
            this.tabOccupancy.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabOccupancy.Location = new System.Drawing.Point(4, 29);
            this.tabOccupancy.Name = "tabOccupancy";
            this.tabOccupancy.Size = new System.Drawing.Size(1226, 553);
            this.tabOccupancy.TabIndex = 1;
            this.tabOccupancy.Text = "🛏️ تقارير الإشغال";
            // 
            // tabGuests
            // 
            this.tabGuests.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabGuests.Location = new System.Drawing.Point(4, 29);
            this.tabGuests.Name = "tabGuests";
            this.tabGuests.Size = new System.Drawing.Size(1226, 553);
            this.tabGuests.TabIndex = 2;
            this.tabGuests.Text = "👥 تقارير النزلاء";
            // 
            // tabServices
            // 
            this.tabServices.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabServices.Location = new System.Drawing.Point(4, 29);
            this.tabServices.Name = "tabServices";
            this.tabServices.Size = new System.Drawing.Size(1226, 553);
            this.tabServices.TabIndex = 3;
            this.tabServices.Text = "🛎️ تقارير الخدمات";
            // 
            // tabMaintenance
            // 
            this.tabMaintenance.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.tabMaintenance.Location = new System.Drawing.Point(4, 29);
            this.tabMaintenance.Name = "tabMaintenance";
            this.tabMaintenance.Size = new System.Drawing.Size(1226, 553);
            this.tabMaintenance.TabIndex = 4;
            this.tabMaintenance.Text = "🔧 تقارير الصيانة";
            // 
            // StatisticalReportsForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1234, 711);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlFilterBar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "StatisticalReportsForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "شاشة التقارير الإحصائية والتحليلات الإدارية";
            this.pnlHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        // Header Panel
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;

        // Filter Bar & Action buttons
        private System.Windows.Forms.Panel pnlFilterBar;
        private System.Windows.Forms.RadioButton rdoToday;
        private System.Windows.Forms.RadioButton rdoWeek;
        private System.Windows.Forms.RadioButton rdoMonth;
        private System.Windows.Forms.RadioButton rdoYear;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Button btnApply;

        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnPrintReport;

        // Tab Control
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabRevenue;
        private System.Windows.Forms.TabPage tabOccupancy;
        private System.Windows.Forms.TabPage tabGuests;
        private System.Windows.Forms.TabPage tabServices;
        private System.Windows.Forms.TabPage tabMaintenance;

        // Tab 1: Revenue Reports
        private System.Windows.Forms.Panel pnlRevCardsContainer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRevDaily;
        private System.Windows.Forms.DataGridView dgvRevList;

        // Tab 2: Occupancy Reports
        private System.Windows.Forms.Panel pnlOccCardsContainer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOccDemand;

        // Tab 3: Guests Reports
        private System.Windows.Forms.Panel pnlGuestsCardsContainer;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGuestsGender;
        private System.Windows.Forms.DataGridView dgvGuestsVisits;

        // Tab 4: Services Reports
        private System.Windows.Forms.DataVisualization.Charting.Chart chartServicesVolume;

        // Tab 5: Maintenance Reports
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMaintPriority;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMaintStatus;
    }
}
