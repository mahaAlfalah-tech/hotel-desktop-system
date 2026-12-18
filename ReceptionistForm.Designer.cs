namespace HotelManagementSystem
{
    partial class ReceptionistForm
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
            this.sidebarPanel = new System.Windows.Forms.Panel();
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.panelMain = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidebarPanel.Location = new System.Drawing.Point(1090, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(260, 749);
            this.sidebarPanel.TabIndex = 0;
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlTopHeader.Size = new System.Drawing.Size(1090, 140);
            this.pnlTopHeader.TabIndex = 1;
            // 
            // panelMain
            // 
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 140);
            this.panelMain.Name = "panelMain";
            this.panelMain.Padding = new System.Windows.Forms.Padding(15, 0, 15, 15);
            this.panelMain.Size = new System.Drawing.Size(1090, 609);
            this.panelMain.TabIndex = 2;
            // 
            // ReceptionistForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1350, 749);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.pnlTopHeader);
            this.Controls.Add(this.sidebarPanel);
            this.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "ReceptionistForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "شاشة موظف الاستقبال - فندق السرايا الفاخر";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
        }

        #endregion

        // Layout Containers
        private System.Windows.Forms.Panel sidebarPanel;
        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Panel panelMain;

        // Header controls
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Timer tmrKpis;

        // KPI controls
        private System.Windows.Forms.Panel cardAvailableRooms;
        private System.Windows.Forms.Panel cardArrivalsToday;
        private System.Windows.Forms.Panel cardDeparturesToday;
        private System.Windows.Forms.Label lblAvailRoomsVal;
        private System.Windows.Forms.Label lblArrivalsVal;
        private System.Windows.Forms.Label lblDeparturesVal;

        // Sidebar tracking
        private System.Windows.Forms.Panel _activeButton = null;
        private System.Drawing.Image _logoImage = null;

        // Cached controls for smooth instant transitions (no lag)
        private BookingsListForm _bookingsForm = null;
        private GuestsManagementForm _guestsForm = null;
        private PaymentsForm _paymentsForm = null;
        private RoomsControl _roomsControl = null;
        private MaintenanceForm _maintForm = null;
    }
}
