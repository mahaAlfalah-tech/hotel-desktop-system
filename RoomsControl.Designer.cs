namespace HotelManagementSystem
{
    partial class RoomsControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this._titlePanel = new System.Windows.Forms.Panel();
            this._titleLabel = new System.Windows.Forms.Label();
            this._statsPanel = new System.Windows.Forms.Panel();
            this._toolbarPanel = new System.Windows.Forms.Panel();
            this._roomsAreaPanel = new System.Windows.Forms.Panel();
            this._roomsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._titlePanel.SuspendLayout();
            this._roomsAreaPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _titlePanel
            // 
            this._titlePanel.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this._titlePanel.Controls.Add(this._titleLabel);
            this._titlePanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._titlePanel.Location = new System.Drawing.Point(0, 0);
            this._titlePanel.Name = "_titlePanel";
            this._titlePanel.Size = new System.Drawing.Size(1100, 75);
            this._titlePanel.TabIndex = 0;
            // 
            // _titleLabel
            // 
            this._titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._titleLabel.Font = new System.Drawing.Font("Cairo", 13F, System.Drawing.FontStyle.Bold);
            this._titleLabel.ForeColor = System.Drawing.Color.White;
            this._titleLabel.Location = new System.Drawing.Point(0, 0);
            this._titleLabel.Name = "_titleLabel";
            this._titleLabel.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this._titleLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this._titleLabel.Size = new System.Drawing.Size(1100, 75);
            this._titleLabel.TabIndex = 0;
            this._titleLabel.Text = "🛏️  إدارة الغرف";
            this._titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _statsPanel
            // 
            this._statsPanel.BackColor = System.Drawing.Color.Transparent;
            this._statsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._statsPanel.Location = new System.Drawing.Point(0, 75);
            this._statsPanel.Name = "_statsPanel";
            this._statsPanel.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this._statsPanel.Size = new System.Drawing.Size(1100, 110);
            this._statsPanel.TabIndex = 1;
            // 
            // _toolbarPanel
            // 
            this._toolbarPanel.BackColor = System.Drawing.Color.Transparent;
            this._toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._toolbarPanel.Location = new System.Drawing.Point(0, 185);
            this._toolbarPanel.Name = "_toolbarPanel";
            this._toolbarPanel.Padding = new System.Windows.Forms.Padding(16, 8, 16, 0);
            this._toolbarPanel.Size = new System.Drawing.Size(1100, 44);
            this._toolbarPanel.TabIndex = 2;
            // 
            // _roomsAreaPanel
            // 
            this._roomsAreaPanel.AutoScroll = false;
            this._roomsAreaPanel.BackColor = System.Drawing.Color.Transparent;
            this._roomsAreaPanel.Controls.Add(this._roomsFlow);
            this._roomsAreaPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._roomsAreaPanel.Location = new System.Drawing.Point(0, 229);
            this._roomsAreaPanel.Name = "_roomsAreaPanel";
            this._roomsAreaPanel.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
            this._roomsAreaPanel.Size = new System.Drawing.Size(1100, 471);
            this._roomsAreaPanel.TabIndex = 3;
            // 
            // _roomsFlow
            // 
            this._roomsFlow.AutoScroll = true;
            this._roomsFlow.BackColor = System.Drawing.Color.Transparent;
            this._roomsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._roomsFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._roomsFlow.Location = new System.Drawing.Point(16, 8);
            this._roomsFlow.Name = "_roomsFlow";
            this._roomsFlow.Padding = new System.Windows.Forms.Padding(4);
            this._roomsFlow.Size = new System.Drawing.Size(1068, 447);
            this._roomsFlow.TabIndex = 0;
            // 
            // RoomsControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.Controls.Add(this._roomsAreaPanel);
            this.Controls.Add(this._toolbarPanel);
            this.Controls.Add(this._statsPanel);
            this.Controls.Add(this._titlePanel);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "RoomsControl";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(1100, 700);
            this._titlePanel.ResumeLayout(false);
            this._roomsAreaPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _titlePanel;
        private System.Windows.Forms.Label _titleLabel;
        private System.Windows.Forms.Panel _statsPanel;
        private System.Windows.Forms.Panel _toolbarPanel;
        private StatCard _cardAvailable;
        private StatCard _cardOccupied;
        private StatCard _cardMaintenance;
        private StatCard _cardCleaning;
        private System.Windows.Forms.Panel _roomsAreaPanel;
        private System.Windows.Forms.FlowLayoutPanel _roomsFlow;
    }
}
