namespace HotelManagementSystem
{
    partial class FinancialReportForm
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
            this.lblHeaderSubTitle = new System.Windows.Forms.Label();
            this.lblIssueDetails = new System.Windows.Forms.Label();
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlMainBody = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlToolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblIssueDetails);
            this.pnlHeader.Controls.Add(this.lblHeaderSubTitle);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(20, 15, 20, 15);
            this.pnlHeader.Size = new System.Drawing.Size(1084, 110);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Font = new System.Drawing.Font("Cairo", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblHeaderTitle.Location = new System.Drawing.Point(564, 15);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeaderTitle.Size = new System.Drawing.Size(500, 35);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "فندق السرايا";
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblHeaderSubTitle
            // 
            this.lblHeaderSubTitle.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this.lblHeaderSubTitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblHeaderSubTitle.Location = new System.Drawing.Point(564, 52);
            this.lblHeaderSubTitle.Name = "lblHeaderSubTitle";
            this.lblHeaderSubTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeaderSubTitle.Size = new System.Drawing.Size(500, 26);
            this.lblHeaderSubTitle.TabIndex = 1;
            this.lblHeaderSubTitle.Text = "📈  التقرير المالي وتحليل إيرادات الفندق الدوري المعتمد";
            this.lblHeaderSubTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIssueDetails
            // 
            this.lblIssueDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.lblIssueDetails.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.lblIssueDetails.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblIssueDetails.Location = new System.Drawing.Point(20, 15);
            this.lblIssueDetails.Name = "lblIssueDetails";
            this.lblIssueDetails.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblIssueDetails.Size = new System.Drawing.Size(500, 80);
            this.lblIssueDetails.TabIndex = 2;
            this.lblIssueDetails.Text = "تاريخ الإصدار:";
            this.lblIssueDetails.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.Transparent;
            this.pnlToolbar.Controls.Add(this.btnClose);
            this.pnlToolbar.Controls.Add(this.btnPrintReport);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 110);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.pnlToolbar.Size = new System.Drawing.Size(1084, 60);
            this.pnlToolbar.TabIndex = 1;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.btnPrintReport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPrintReport.FlatAppearance.BorderSize = 0;
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(20, 10);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(250, 40);
            this.btnPrintReport.TabIndex = 0;
            this.btnPrintReport.Text = "🖨️  طباعة ومعاينة التقرير المالي";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            this.btnPrintReport.Click += new System.EventHandler(this.btnPrintReport_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnClose.Location = new System.Drawing.Point(285, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "إغلاق التقرير";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // pnlMainBody
            // 
            this.pnlMainBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlMainBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainBody.Location = new System.Drawing.Point(0, 170);
            this.pnlMainBody.Name = "pnlMainBody";
            this.pnlMainBody.Padding = new System.Windows.Forms.Padding(20, 0, 20, 15);
            this.pnlMainBody.Size = new System.Drawing.Size(1084, 571);
            this.pnlMainBody.TabIndex = 2;
            // 
            // FinancialReportForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1084, 741);
            this.Controls.Add(this.pnlMainBody);
            this.Controls.Add(this.pnlToolbar);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FinancialReportForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "التقرير المالي وتحليل إيرادات الفندق الدوري";
            this.pnlHeader.ResumeLayout(false);
            this.pnlToolbar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubTitle;
        private System.Windows.Forms.Label lblIssueDetails;

        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Panel pnlMainBody;
        private System.Windows.Forms.TableLayoutPanel tlpTables;
        private System.Windows.Forms.Panel pnlRoomTypeRevenue;
        private System.Windows.Forms.Panel pnlMonthlyPerformance;
        private System.Windows.Forms.Panel pnlTechnicalFooter;

        private System.Windows.Forms.DataGridView dgvRoomTypeRevenue;
        private System.Windows.Forms.DataGridView dgvMonthlyPerformance;

        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Button btnClose;
    }
}
