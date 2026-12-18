namespace HotelManagementSystem
{
    partial class HousekeepingDialog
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
            this._pnlHeader = new System.Windows.Forms.Panel();
            this._lblHeaderTitle = new System.Windows.Forms.Label();
            this._lblPendingCount = new System.Windows.Forms.Label();
            this._pnlFooter = new System.Windows.Forms.Panel();
            this._btnMarkAll = new System.Windows.Forms.Button();
            this._btnCleanSelected = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this._scrollPanel = new System.Windows.Forms.Panel();
            this._cardsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._pnlHeader.SuspendLayout();
            this._pnlFooter.SuspendLayout();
            this._scrollPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _pnlHeader
            // 
            this._pnlHeader.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this._pnlHeader.Controls.Add(this._lblPendingCount);
            this._pnlHeader.Controls.Add(this._lblHeaderTitle);
            this._pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlHeader.Location = new System.Drawing.Point(0, 0);
            this._pnlHeader.Name = "_pnlHeader";
            this._pnlHeader.Size = new System.Drawing.Size(684, 80);
            this._pnlHeader.TabIndex = 0;
            // 
            // _lblHeaderTitle
            // 
            this._lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblHeaderTitle.Font = new System.Drawing.Font("Cairo", 16F, System.Drawing.FontStyle.Bold);
            this._lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this._lblHeaderTitle.Location = new System.Drawing.Point(0, 0);
            this._lblHeaderTitle.Name = "_lblHeaderTitle";
            this._lblHeaderTitle.Size = new System.Drawing.Size(684, 58);
            this._lblHeaderTitle.TabIndex = 0;
            this._lblHeaderTitle.Text = "🧹  اعتماد التنظيف";
            this._lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblPendingCount
            // 
            this._lblPendingCount.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblPendingCount.Font = new System.Drawing.Font("Cairo", 10F);
            this._lblPendingCount.ForeColor = System.Drawing.Color.FromArgb(224, 247, 250);
            this._lblPendingCount.Location = new System.Drawing.Point(0, 58);
            this._lblPendingCount.Name = "_lblPendingCount";
            this._lblPendingCount.Size = new System.Drawing.Size(684, 22);
            this._lblPendingCount.TabIndex = 1;
            this._lblPendingCount.Text = "غرف بانتظار اعتماد التنظيف";
            this._lblPendingCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _pnlFooter
            // 
            this._pnlFooter.BackColor = System.Drawing.Color.White;
            this._pnlFooter.Controls.Add(this._btnMarkAll);
            this._pnlFooter.Controls.Add(this._btnCleanSelected);
            this._pnlFooter.Controls.Add(this._btnClose);
            this._pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlFooter.Location = new System.Drawing.Point(0, 465);
            this._pnlFooter.Name = "_pnlFooter";
            this._pnlFooter.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this._pnlFooter.Size = new System.Drawing.Size(684, 56);
            this._pnlFooter.TabIndex = 1;
            // 
            // _btnMarkAll
            // 
            this._btnMarkAll.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this._btnMarkAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnMarkAll.FlatAppearance.BorderSize = 0;
            this._btnMarkAll.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(30, 139, 77);
            this._btnMarkAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnMarkAll.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this._btnMarkAll.ForeColor = System.Drawing.Color.White;
            this._btnMarkAll.Location = new System.Drawing.Point(16, 10);
            this._btnMarkAll.Name = "_btnMarkAll";
            this._btnMarkAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this._btnMarkAll.Size = new System.Drawing.Size(180, 36);
            this._btnMarkAll.TabIndex = 0;
            this._btnMarkAll.Text = "🧹  اعتماد جميع الغرف";
            this._btnMarkAll.UseVisualStyleBackColor = false;
            this._btnMarkAll.Click += new System.EventHandler(this.BtnMarkAll_Click);
            // 
            // _btnCleanSelected
            // 
            this._btnCleanSelected.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this._btnCleanSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCleanSelected.FlatAppearance.BorderSize = 0;
            this._btnCleanSelected.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this._btnCleanSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCleanSelected.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this._btnCleanSelected.ForeColor = System.Drawing.Color.White;
            this._btnCleanSelected.Location = new System.Drawing.Point(206, 10);
            this._btnCleanSelected.Name = "_btnCleanSelected";
            this._btnCleanSelected.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this._btnCleanSelected.Size = new System.Drawing.Size(210, 36);
            this._btnCleanSelected.TabIndex = 1;
            this._btnCleanSelected.Text = "✅  اعتماد الغرف المحددة";
            this._btnCleanSelected.UseVisualStyleBackColor = false;
            this._btnCleanSelected.Click += new System.EventHandler(this.BtnCleanSelected_Click);
            // 
            // _btnClose
            // 
            this._btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnClose.BackColor = System.Drawing.Color.FromArgb(189, 195, 199);
            this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._btnClose.FlatAppearance.BorderSize = 0;
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.Font = new System.Drawing.Font("Cairo", 11F);
            this._btnClose.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this._btnClose.Location = new System.Drawing.Point(564, 10);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(100, 36);
            this._btnClose.TabIndex = 2;
            this._btnClose.Text = "إغلاق";
            this._btnClose.UseVisualStyleBackColor = false;
            // 
            // _scrollPanel
            // 
            this._scrollPanel.BackColor = System.Drawing.Color.Transparent;
            this._scrollPanel.Controls.Add(this._cardsFlow);
            this._scrollPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scrollPanel.Location = new System.Drawing.Point(0, 80);
            this._scrollPanel.Name = "_scrollPanel";
            this._scrollPanel.Padding = new System.Windows.Forms.Padding(12);
            this._scrollPanel.Size = new System.Drawing.Size(684, 385);
            this._scrollPanel.TabIndex = 2;
            // 
            // _cardsFlow
            // 
            this._cardsFlow.AutoScroll = true;
            this._cardsFlow.BackColor = System.Drawing.Color.Transparent;
            this._cardsFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cardsFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this._cardsFlow.Location = new System.Drawing.Point(12, 12);
            this._cardsFlow.Name = "_cardsFlow";
            this._cardsFlow.Padding = new System.Windows.Forms.Padding(4);
            this._cardsFlow.Size = new System.Drawing.Size(660, 361);
            this._cardsFlow.TabIndex = 0;
            // 
            // HousekeepingDialog
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(684, 521);
            this.Controls.Add(this._scrollPanel);
            this.Controls.Add(this._pnlFooter);
            this.Controls.Add(this._pnlHeader);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HousekeepingDialog";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "🧹  اعتماد التنظيف - Housekeeping Verification";
            this._pnlHeader.ResumeLayout(false);
            this._pnlFooter.ResumeLayout(false);
            this._scrollPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _pnlHeader;
        private System.Windows.Forms.Label _lblHeaderTitle;
        private System.Windows.Forms.Label _lblPendingCount;
        private System.Windows.Forms.Panel _pnlFooter;
        private System.Windows.Forms.Button _btnMarkAll;
        private System.Windows.Forms.Button _btnCleanSelected;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.Panel _scrollPanel;
        private System.Windows.Forms.FlowLayoutPanel _cardsFlow;
    }
}
