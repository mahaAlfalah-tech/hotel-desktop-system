using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    partial class MaintenanceForm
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
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle miniHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle miniCellStyle = new System.Windows.Forms.DataGridViewCellStyle();

            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();

            this.pnlStats = new System.Windows.Forms.Panel();
            this.cardNew = new System.Windows.Forms.Panel();
            this.cardInProgress = new System.Windows.Forms.Panel();
            this.cardCritical = new System.Windows.Forms.Panel();
            this.cardCompleted = new System.Windows.Forms.Panel();

            this.pnlFilters = new System.Windows.Forms.Panel();
            this.pnlFiltersInner = new System.Windows.Forms.Panel();
            this.lblSearchRoom = new System.Windows.Forms.Label();
            this.txtSearchRoom = new System.Windows.Forms.TextBox();
            this.lblFilterStatus = new System.Windows.Forms.Label();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.lblFilterPriority = new System.Windows.Forms.Label();
            this.cmbFilterPriority = new System.Windows.Forms.ComboBox();
            this.lblFilterType = new System.Windows.Forms.Label();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.lblFilterDate = new System.Windows.Forms.Label();
            this.dtpFilterDate = new System.Windows.Forms.DateTimePicker();
            this.btnResetFilters = new System.Windows.Forms.Button();

            this.pnlMainSplit = new System.Windows.Forms.Panel();
            this.pnlLeftColumn = new System.Windows.Forms.Panel();
            this.pnlRightColumn = new System.Windows.Forms.Panel();
            this.pnlLeftSpacer = new System.Windows.Forms.Panel();
            this.pnlLeftSpacer2 = new System.Windows.Forms.Panel();

            // Right side grid container
            this.pnlGridContainer = new System.Windows.Forms.Panel();
            this.dgvRequests = new System.Windows.Forms.DataGridView();

            // Left side panels
            this.pnlActionsCard = new System.Windows.Forms.Panel();
            this.lblActionsTitle = new System.Windows.Forms.Label();
            this.lblSelectPrompt = new System.Windows.Forms.Label();
            this.lblAssignTech = new System.Windows.Forms.Label();
            this.cmbTechnician = new System.Windows.Forms.ComboBox();
            this.btnAssignTech = new System.Windows.Forms.Button();
            this.btnMarkCompleted = new System.Windows.Forms.Button();
            this.lblPostpone = new System.Windows.Forms.Label();
            this.cmbNewStatus = new System.Windows.Forms.ComboBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnOpenAddDialog = new System.Windows.Forms.Button();

            this.lblDetailLocation = new System.Windows.Forms.Label();
            this.lblDetailIssueType = new System.Windows.Forms.Label();
            this.lblDetailPriority = new System.Windows.Forms.Label();
            this.lblDetailTech = new System.Windows.Forms.Label();
            this.lblDetailStatus = new System.Windows.Forms.Label();
            this.lblDetailDescTitle = new System.Windows.Forms.Label();
            this.txtDetailDesc = new System.Windows.Forms.TextBox();

            this.pnlHeader.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.pnlFiltersInner.SuspendLayout();
            this.pnlMainSplit.SuspendLayout();
            this.pnlLeftColumn.SuspendLayout();
            this.pnlRightColumn.SuspendLayout();
            this.pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).BeginInit();
            this.pnlActionsCard.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 65);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Cairo", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(0, 0);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(1200, 65);
            this.lblHeaderTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblHeaderTitle.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.lblHeaderTitle.Text = "🔧  إدارة الصيانة";
            // 
            // lblHeaderSubtitle
            // 
            this.lblHeaderSubtitle = new System.Windows.Forms.Label();
            this.lblHeaderSubtitle.Visible = false;
            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.cardCompleted);
            this.pnlStats.Controls.Add(this.cardCritical);
            this.pnlStats.Controls.Add(this.cardInProgress);
            this.pnlStats.Controls.Add(this.cardNew);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Location = new System.Drawing.Point(0, 70);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
            this.pnlStats.Size = new System.Drawing.Size(1200, 124);
            this.pnlStats.TabIndex = 1;
            this.pnlStats.Resize += new System.EventHandler(this.pnlStats_Resize);
            // 
            // cardNew
            // 
            this.cardNew.BackColor = System.Drawing.Color.White;
            this.cardNew.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardNew.Location = new System.Drawing.Point(920, 10);
            this.cardNew.Name = "cardNew";
            this.cardNew.Size = new System.Drawing.Size(250, 88);
            this.cardNew.TabIndex = 0;
            this.cardNew.Paint += new System.Windows.Forms.PaintEventHandler(this.CardNew_Paint);
            // 
            // cardInProgress
            // 
            this.cardInProgress.BackColor = System.Drawing.Color.White;
            this.cardInProgress.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardInProgress.Location = new System.Drawing.Point(650, 10);
            this.cardInProgress.Name = "cardInProgress";
            this.cardInProgress.Size = new System.Drawing.Size(250, 88);
            this.cardInProgress.TabIndex = 1;
            this.cardInProgress.Paint += new System.Windows.Forms.PaintEventHandler(this.CardInProgress_Paint);
            // 
            // cardCritical
            // 
            this.cardCritical.BackColor = System.Drawing.Color.White;
            this.cardCritical.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardCritical.Location = new System.Drawing.Point(380, 10);
            this.cardCritical.Name = "cardCritical";
            this.cardCritical.Size = new System.Drawing.Size(250, 88);
            this.cardCritical.TabIndex = 2;
            this.cardCritical.Paint += new System.Windows.Forms.PaintEventHandler(this.CardCritical_Paint);
            // 
            // cardCompleted
            // 
            this.cardCompleted.BackColor = System.Drawing.Color.White;
            this.cardCompleted.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardCompleted.Location = new System.Drawing.Point(16, 10);
            this.cardCompleted.Name = "cardCompleted";
            this.cardCompleted.Size = new System.Drawing.Size(250, 88);
            this.cardCompleted.TabIndex = 3;
            this.cardCompleted.Paint += new System.Windows.Forms.PaintEventHandler(this.CardCompleted_Paint);
            // 
            // pnlFilters
            // 
            this.pnlFilters.Controls.Add(this.pnlFiltersInner);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(0, 180);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(16, 2, 16, 2);
            this.pnlFilters.Size = new System.Drawing.Size(1200, 52);
            this.pnlFilters.TabIndex = 2;
            // 
            // pnlFiltersInner
            // 
            this.pnlFiltersInner.BackColor = System.Drawing.Color.White;
            this.pnlFiltersInner.Controls.Add(this.btnResetFilters);
            this.pnlFiltersInner.Controls.Add(this.dtpFilterDate);
            this.pnlFiltersInner.Controls.Add(this.lblFilterDate);
            this.pnlFiltersInner.Controls.Add(this.cmbFilterType);
            this.pnlFiltersInner.Controls.Add(this.lblFilterType);
            this.pnlFiltersInner.Controls.Add(this.cmbFilterPriority);
            this.pnlFiltersInner.Controls.Add(this.lblFilterPriority);
            this.pnlFiltersInner.Controls.Add(this.cmbFilterStatus);
            this.pnlFiltersInner.Controls.Add(this.lblFilterStatus);
            this.pnlFiltersInner.Controls.Add(this.txtSearchRoom);
            this.pnlFiltersInner.Controls.Add(this.lblSearchRoom);
            this.pnlFiltersInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFiltersInner.Location = new System.Drawing.Point(16, 8);
            this.pnlFiltersInner.Name = "pnlFiltersInner";
            this.pnlFiltersInner.Size = new System.Drawing.Size(1168, 48);
            this.pnlFiltersInner.TabIndex = 0;
            this.pnlFiltersInner.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFiltersInner_Paint);
            // 
            // lblSearchRoom
            // 
            this.lblSearchRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSearchRoom.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearchRoom.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblSearchRoom.Location = new System.Drawing.Point(1088, 12);
            this.lblSearchRoom.Name = "lblSearchRoom";
            this.lblSearchRoom.Size = new System.Drawing.Size(70, 24);
            this.lblSearchRoom.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblSearchRoom.Text = "بحث الغرفة";
            // 
            // txtSearchRoom
            // 
            this.txtSearchRoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchRoom.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.txtSearchRoom.Location = new System.Drawing.Point(950, 9);
            this.txtSearchRoom.Name = "txtSearchRoom";
            this.txtSearchRoom.Size = new System.Drawing.Size(132, 31);
            this.txtSearchRoom.TabIndex = 0;
            this.txtSearchRoom.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSearchRoom.TextChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblFilterStatus
            // 
            this.lblFilterStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFilterStatus.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterStatus.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblFilterStatus.Location = new System.Drawing.Point(884, 12);
            this.lblFilterStatus.Name = "lblFilterStatus";
            this.lblFilterStatus.Size = new System.Drawing.Size(60, 24);
            this.lblFilterStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFilterStatus.Text = "الحالة";
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbFilterStatus.Location = new System.Drawing.Point(760, 9);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(118, 34);
            this.cmbFilterStatus.TabIndex = 1;
            this.cmbFilterStatus.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblFilterPriority
            // 
            this.lblFilterPriority.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFilterPriority.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterPriority.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblFilterPriority.Location = new System.Drawing.Point(682, 12);
            this.lblFilterPriority.Name = "lblFilterPriority";
            this.lblFilterPriority.Size = new System.Drawing.Size(72, 24);
            this.lblFilterPriority.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFilterPriority.Text = "الأولوية";
            // 
            // cmbFilterPriority
            // 
            this.cmbFilterPriority.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterPriority.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbFilterPriority.Location = new System.Drawing.Point(560, 9);
            this.cmbFilterPriority.Name = "cmbFilterPriority";
            this.cmbFilterPriority.Size = new System.Drawing.Size(118, 34);
            this.cmbFilterPriority.TabIndex = 2;
            this.cmbFilterPriority.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblFilterType
            // 
            this.lblFilterType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFilterType.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterType.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblFilterType.Location = new System.Drawing.Point(488, 12);
            this.lblFilterType.Name = "lblFilterType";
            this.lblFilterType.Size = new System.Drawing.Size(66, 24);
            this.lblFilterType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFilterType.Text = "الأنواع";
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbFilterType.Location = new System.Drawing.Point(370, 9);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(112, 34);
            this.cmbFilterType.TabIndex = 3;
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // lblFilterDate
            // 
            this.lblFilterDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFilterDate.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterDate.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblFilterDate.Location = new System.Drawing.Point(302, 12);
            this.lblFilterDate.Name = "lblFilterDate";
            this.lblFilterDate.Size = new System.Drawing.Size(62, 24);
            this.lblFilterDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblFilterDate.Text = "التاريخ";
            // 
            // dtpFilterDate
            // 
            this.dtpFilterDate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.dtpFilterDate.Checked = false;
            this.dtpFilterDate.Font = new System.Drawing.Font("Cairo", 8.5F);
            this.dtpFilterDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFilterDate.Location = new System.Drawing.Point(150, 10);
            this.dtpFilterDate.Name = "dtpFilterDate";
            this.dtpFilterDate.ShowCheckBox = true;
            this.dtpFilterDate.Size = new System.Drawing.Size(146, 29);
            this.dtpFilterDate.TabIndex = 4;
            this.dtpFilterDate.ValueChanged += new System.EventHandler(this.FilterControl_Changed);
            // 
            // btnResetFilters
            // 
            this.btnResetFilters.BackColor = System.Drawing.Color.FromArgb(189, 195, 199);
            this.btnResetFilters.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetFilters.FlatAppearance.BorderSize = 0;
            this.btnResetFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilters.Font = new System.Drawing.Font("Segoe UI Emoji", 10F);
            this.btnResetFilters.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnResetFilters.Location = new System.Drawing.Point(12, 8);
            this.btnResetFilters.Name = "btnResetFilters";
            this.btnResetFilters.Size = new System.Drawing.Size(66, 32);
            this.btnResetFilters.TabIndex = 5;
            this.btnResetFilters.Text = "🔄";
            this.btnResetFilters.UseVisualStyleBackColor = false;
            this.btnResetFilters.Click += new System.EventHandler(this.btnResetFilters_Click);
            // 
            // pnlMainSplit
            // 
            this.pnlMainSplit.Controls.Add(this.pnlRightColumn);
            this.pnlMainSplit.Controls.Add(this.pnlLeftColumn);
            this.pnlMainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMainSplit.Location = new System.Drawing.Point(0, 244);
            this.pnlMainSplit.Name = "pnlMainSplit";
            this.pnlMainSplit.Size = new System.Drawing.Size(1200, 524);
            this.pnlMainSplit.TabIndex = 3;
            // 
            // pnlLeftColumn
            // 
            this.pnlLeftColumn.AutoScroll = true;
            this.pnlLeftColumn.Controls.Add(this.pnlActionsCard);
            this.pnlLeftColumn.Controls.Add(this.pnlLeftSpacer);
            this.pnlLeftColumn.Controls.Add(this.btnOpenAddDialog);
            this.pnlLeftColumn.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftColumn.Location = new System.Drawing.Point(0, 0);
            this.pnlLeftColumn.Name = "pnlLeftColumn";
            this.pnlLeftColumn.Padding = new System.Windows.Forms.Padding(16, 2, 8, 16);
            this.pnlLeftColumn.Size = new System.Drawing.Size(360, 524);
            this.pnlLeftColumn.TabIndex = 0;
            // 
            // pnlLeftSpacer
            // 
            this.pnlLeftSpacer.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftSpacer.Height = 12;
            this.pnlLeftSpacer.BackColor = System.Drawing.Color.Transparent;
            // 
            // pnlLeftSpacer2
            // 
            this.pnlLeftSpacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLeftSpacer2.Height = 12;
            this.pnlLeftSpacer2.BackColor = System.Drawing.Color.Transparent;
            // 
            // pnlRightColumn
            // 
            this.pnlRightColumn.Controls.Add(this.pnlGridContainer);
            this.pnlRightColumn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRightColumn.Location = new System.Drawing.Point(360, 0);
            this.pnlRightColumn.Name = "pnlRightColumn";
            this.pnlRightColumn.Padding = new System.Windows.Forms.Padding(8, 2, 16, 16);
            this.pnlRightColumn.Size = new System.Drawing.Size(840, 524);
            this.pnlRightColumn.TabIndex = 1;
            // 
            // pnlGridContainer
            // 
            this.pnlGridContainer.BackColor = System.Drawing.Color.White;
            this.pnlGridContainer.Controls.Add(this.dgvRequests);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.Location = new System.Drawing.Point(8, 8);
            this.pnlGridContainer.Name = "pnlGridContainer";
            this.pnlGridContainer.Size = new System.Drawing.Size(776, 500);
            this.pnlGridContainer.TabIndex = 0;
            this.pnlGridContainer.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGridContainer_Paint);
            // 
            // dgvRequests
            // 
            this.dgvRequests.AllowUserToAddRows = false;
            this.dgvRequests.AllowUserToDeleteRows = false;
            this.dgvRequests.AllowUserToResizeRows = false;
            this.dgvRequests.BackgroundColor = System.Drawing.Color.White;
            this.dgvRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRequests.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRequests.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            
            headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(54, 150, 252);
            headerStyle.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.ForeColor = System.Drawing.Color.White;
            headerStyle.SelectionBackColor = System.Drawing.Color.FromArgb(54, 150, 252);
            headerStyle.SelectionForeColor = System.Drawing.Color.White;
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            this.dgvRequests.ColumnHeadersHeight = 45;
            this.dgvRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            
            cellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            cellStyle.BackColor = System.Drawing.Color.White;
            cellStyle.Font = new System.Drawing.Font("Cairo", 9.5F);
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 245, 225);
            cellStyle.SelectionForeColor = System.Drawing.Color.Black;
            cellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRequests.DefaultCellStyle = cellStyle;
            
            this.dgvRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRequests.EnableHeadersVisualStyles = false;
            this.dgvRequests.GridColor = System.Drawing.Color.FromArgb(235, 239, 243);
            this.dgvRequests.Location = new System.Drawing.Point(0, 0);
            this.dgvRequests.MultiSelect = false;
            this.dgvRequests.Name = "dgvRequests";
            this.dgvRequests.ReadOnly = true;
            this.dgvRequests.RowHeadersVisible = false;
            
            alternatingStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            alternatingStyle.SelectionBackColor = System.Drawing.Color.FromArgb(220, 245, 225);
            alternatingStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvRequests.AlternatingRowsDefaultCellStyle = alternatingStyle;
            
            this.dgvRequests.RowTemplate.Height = 40;
            this.dgvRequests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRequests.Size = new System.Drawing.Size(776, 500);
            this.dgvRequests.TabIndex = 0;
            this.dgvRequests.SelectionChanged += new System.EventHandler(this.dgvRequests_SelectionChanged);
            // 
            // btnOpenAddDialog
            // 
            this.btnOpenAddDialog.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.btnOpenAddDialog.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOpenAddDialog.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOpenAddDialog.FlatAppearance.BorderSize = 0;
            this.btnOpenAddDialog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpenAddDialog.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnOpenAddDialog.ForeColor = System.Drawing.Color.White;
            this.btnOpenAddDialog.Location = new System.Drawing.Point(16, 8);
            this.btnOpenAddDialog.Name = "btnOpenAddDialog";
            this.btnOpenAddDialog.Size = new System.Drawing.Size(336, 46);
            this.btnOpenAddDialog.TabIndex = 0;
            this.btnOpenAddDialog.Text = "➕ تسجيل بلاغ صيانة جديد";
            this.btnOpenAddDialog.UseVisualStyleBackColor = false;
            this.btnOpenAddDialog.Click += new System.EventHandler(this.btnOpenAddDialog_Click);
            // 
            // pnlActionsCard
            // 
            this.pnlActionsCard.BackColor = System.Drawing.Color.White;
            this.pnlActionsCard.Controls.Add(this.btnUpdateStatus);
            this.pnlActionsCard.Controls.Add(this.cmbNewStatus);
            this.pnlActionsCard.Controls.Add(this.lblPostpone);
            this.pnlActionsCard.Controls.Add(this.btnMarkCompleted);
            this.pnlActionsCard.Controls.Add(this.btnAssignTech);
            this.pnlActionsCard.Controls.Add(this.cmbTechnician);
            this.pnlActionsCard.Controls.Add(this.lblAssignTech);
            this.pnlActionsCard.Controls.Add(this.lblSelectPrompt);
            this.pnlActionsCard.Controls.Add(this.lblActionsTitle);
            this.pnlActionsCard.Controls.Add(this.lblDetailLocation);
            this.pnlActionsCard.Controls.Add(this.lblDetailIssueType);
            this.pnlActionsCard.Controls.Add(this.lblDetailPriority);
            this.pnlActionsCard.Controls.Add(this.lblDetailTech);
            this.pnlActionsCard.Controls.Add(this.lblDetailStatus);
            this.pnlActionsCard.Controls.Add(this.lblDetailDescTitle);
            this.pnlActionsCard.Controls.Add(this.txtDetailDesc);
            this.pnlActionsCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlActionsCard.Location = new System.Drawing.Point(16, 712);
            this.pnlActionsCard.Name = "pnlActionsCard";
            this.pnlActionsCard.Padding = new System.Windows.Forms.Padding(16);
            this.pnlActionsCard.Size = new System.Drawing.Size(376, 460);
            this.pnlActionsCard.TabIndex = 3;
            this.pnlActionsCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLeftCard_Paint);
            // 
            // lblActionsTitle
            // 
            this.lblActionsTitle.Font = new System.Drawing.Font("Cairo", 11F, System.Drawing.FontStyle.Bold);
            this.lblActionsTitle.ForeColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.lblActionsTitle.Location = new System.Drawing.Point(16, 6);
            this.lblActionsTitle.Name = "lblActionsTitle";
            this.lblActionsTitle.Size = new System.Drawing.Size(344, 24);
            this.lblActionsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblActionsTitle.Text = "تفاصيل وإجراءات البلاغ المختار";
            // 
            // lblSelectPrompt
            // 
            this.lblSelectPrompt.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Italic);
            this.lblSelectPrompt.ForeColor = System.Drawing.Color.DimGray;
            this.lblSelectPrompt.Location = new System.Drawing.Point(16, 120);
            this.lblSelectPrompt.Name = "lblSelectPrompt";
            this.lblSelectPrompt.Size = new System.Drawing.Size(344, 100);
            this.lblSelectPrompt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSelectPrompt.Text = "يرجى تحديد بلاغ من الجدول لتطبيق الإجراءات وعرض تفاصيله هنا";
            // 
            // lblDetailLocation
            // 
            this.lblDetailLocation.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailLocation.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblDetailLocation.Location = new System.Drawing.Point(16, 35);
            this.lblDetailLocation.Name = "lblDetailLocation";
            this.lblDetailLocation.Size = new System.Drawing.Size(344, 20);
            this.lblDetailLocation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailLocation.Visible = false;
            // 
            // lblDetailIssueType
            // 
            this.lblDetailIssueType.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailIssueType.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblDetailIssueType.Location = new System.Drawing.Point(16, 60);
            this.lblDetailIssueType.Name = "lblDetailIssueType";
            this.lblDetailIssueType.Size = new System.Drawing.Size(344, 20);
            this.lblDetailIssueType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailIssueType.Visible = false;
            // 
            // lblDetailPriority
            // 
            this.lblDetailPriority.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailPriority.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblDetailPriority.Location = new System.Drawing.Point(16, 85);
            this.lblDetailPriority.Name = "lblDetailPriority";
            this.lblDetailPriority.Size = new System.Drawing.Size(344, 20);
            this.lblDetailPriority.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailPriority.Visible = false;
            // 
            // lblDetailTech
            // 
            this.lblDetailTech.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailTech.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblDetailTech.Location = new System.Drawing.Point(16, 110);
            this.lblDetailTech.Name = "lblDetailTech";
            this.lblDetailTech.Size = new System.Drawing.Size(344, 20);
            this.lblDetailTech.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailTech.Visible = false;
            // 
            // lblDetailStatus
            // 
            this.lblDetailStatus.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailStatus.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.lblDetailStatus.Location = new System.Drawing.Point(16, 135);
            this.lblDetailStatus.Name = "lblDetailStatus";
            this.lblDetailStatus.Size = new System.Drawing.Size(344, 20);
            this.lblDetailStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailStatus.Visible = false;
            // 
            // lblDetailDescTitle
            // 
            this.lblDetailDescTitle.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailDescTitle.ForeColor = System.Drawing.Color.FromArgb(120, 130, 140);
            this.lblDetailDescTitle.Location = new System.Drawing.Point(16, 160);
            this.lblDetailDescTitle.Name = "lblDetailDescTitle";
            this.lblDetailDescTitle.Size = new System.Drawing.Size(344, 20);
            this.lblDetailDescTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblDetailDescTitle.Text = "وصف البلاغ الفني";
            this.lblDetailDescTitle.Visible = false;
            // 
            // txtDetailDesc
            // 
            this.txtDetailDesc.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txtDetailDesc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtDetailDesc.Font = new System.Drawing.Font("Cairo", 9F);
            this.txtDetailDesc.Location = new System.Drawing.Point(16, 185);
            this.txtDetailDesc.Multiline = true;
            this.txtDetailDesc.Name = "txtDetailDesc";
            this.txtDetailDesc.ReadOnly = true;
            this.txtDetailDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDetailDesc.Size = new System.Drawing.Size(344, 60);
            this.txtDetailDesc.TabIndex = 10;
            this.txtDetailDesc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDetailDesc.Visible = false;
            // 
            // lblAssignTech
            // 
            this.lblAssignTech.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAssignTech.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblAssignTech.Location = new System.Drawing.Point(256, 263);
            this.lblAssignTech.Name = "lblAssignTech";
            this.lblAssignTech.Size = new System.Drawing.Size(104, 20);
            this.lblAssignTech.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblAssignTech.Text = "تعيين لفني";
            this.lblAssignTech.Visible = false;
            // 
            // cmbTechnician
            // 
            this.cmbTechnician.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTechnician.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.cmbTechnician.Location = new System.Drawing.Point(130, 260);
            this.cmbTechnician.Name = "cmbTechnician";
            this.cmbTechnician.Size = new System.Drawing.Size(120, 34);
            this.cmbTechnician.TabIndex = 0;
            this.cmbTechnician.Visible = false;
            // 
            // btnAssignTech
            // 
            this.btnAssignTech.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnAssignTech.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAssignTech.FlatAppearance.BorderSize = 0;
            this.btnAssignTech.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAssignTech.Font = new System.Drawing.Font("Cairo", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAssignTech.ForeColor = System.Drawing.Color.White;
            this.btnAssignTech.Location = new System.Drawing.Point(16, 260);
            this.btnAssignTech.Name = "btnAssignTech";
            this.btnAssignTech.Size = new System.Drawing.Size(100, 28);
            this.btnAssignTech.TabIndex = 1;
            this.btnAssignTech.Text = "تعيين الفني";
            this.btnAssignTech.UseVisualStyleBackColor = false;
            this.btnAssignTech.Visible = false;
            this.btnAssignTech.Click += new System.EventHandler(this.btnAssignTech_Click);
            // 
            // btnMarkCompleted
            // 
            this.btnMarkCompleted.BackColor = System.Drawing.Color.FromArgb(46, 189, 127);
            this.btnMarkCompleted.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkCompleted.FlatAppearance.BorderSize = 0;
            this.btnMarkCompleted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkCompleted.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMarkCompleted.ForeColor = System.Drawing.Color.White;
            this.btnMarkCompleted.Location = new System.Drawing.Point(16, 305);
            this.btnMarkCompleted.Name = "btnMarkCompleted";
            this.btnMarkCompleted.Size = new System.Drawing.Size(344, 34);
            this.btnMarkCompleted.TabIndex = 2;
            this.btnMarkCompleted.Text = "اضغط لتسجيل الإنجاز وإغلاق الطلب";
            this.btnMarkCompleted.UseVisualStyleBackColor = false;
            this.btnMarkCompleted.Visible = false;
            this.btnMarkCompleted.Click += new System.EventHandler(this.btnMarkCompleted_Click);
            // 
            // lblPostpone
            // 
            this.lblPostpone.Font = new System.Drawing.Font("Cairo", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPostpone.ForeColor = System.Drawing.Color.FromArgb(80, 90, 100);
            this.lblPostpone.Location = new System.Drawing.Point(256, 353);
            this.lblPostpone.Name = "lblPostpone";
            this.lblPostpone.Size = new System.Drawing.Size(104, 20);
            this.lblPostpone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblPostpone.Text = "حالة الطلب";
            this.lblPostpone.Visible = false;
            // 
            // cmbNewStatus
            // 
            this.cmbNewStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewStatus.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.cmbNewStatus.Location = new System.Drawing.Point(130, 350);
            this.cmbNewStatus.Name = "cmbNewStatus";
            this.cmbNewStatus.Size = new System.Drawing.Size(120, 34);
            this.cmbNewStatus.TabIndex = 3;
            this.cmbNewStatus.Visible = false;
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnUpdateStatus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateStatus.FlatAppearance.BorderSize = 0;
            this.btnUpdateStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateStatus.Font = new System.Drawing.Font("Cairo", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateStatus.ForeColor = System.Drawing.Color.White;
            this.btnUpdateStatus.Location = new System.Drawing.Point(16, 350);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(100, 28);
            this.btnUpdateStatus.TabIndex = 4;
            this.btnUpdateStatus.Text = "تحديث الحالة";
            this.btnUpdateStatus.UseVisualStyleBackColor = false;
            this.btnUpdateStatus.Visible = false;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // MaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1200, 788);
            this.Controls.Add(this.pnlMainSplit);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.pnlStats);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MaintenanceForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "طلبات صيانة الغرف والتكاليف";
            this.Load += new System.EventHandler(this.MaintenanceForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFiltersInner.ResumeLayout(false);
            this.pnlFiltersInner.PerformLayout();
            this.pnlMainSplit.ResumeLayout(false);
            this.pnlLeftColumn.ResumeLayout(false);
            this.pnlRightColumn.ResumeLayout(false);
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRequests)).EndInit();
            this.pnlActionsCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSubtitle;

        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel cardNew;
        private System.Windows.Forms.Panel cardInProgress;
        private System.Windows.Forms.Panel cardCritical;
        private System.Windows.Forms.Panel cardCompleted;

        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.Panel pnlFiltersInner;
        private System.Windows.Forms.Label lblSearchRoom;
        private System.Windows.Forms.TextBox txtSearchRoom;
        private System.Windows.Forms.Label lblFilterStatus;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Label lblFilterPriority;
        private System.Windows.Forms.ComboBox cmbFilterPriority;
        private System.Windows.Forms.Label lblFilterType;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.Label lblFilterDate;
        private System.Windows.Forms.DateTimePicker dtpFilterDate;
        private System.Windows.Forms.Button btnResetFilters;

        private System.Windows.Forms.Panel pnlMainSplit;
        private System.Windows.Forms.Panel pnlLeftColumn;
        private System.Windows.Forms.Panel pnlRightColumn;
        private System.Windows.Forms.Panel pnlLeftSpacer;
        private System.Windows.Forms.Panel pnlLeftSpacer2;

        private System.Windows.Forms.Panel pnlGridContainer;
        private System.Windows.Forms.DataGridView dgvRequests;

        private System.Windows.Forms.Panel pnlActionsCard;
        private System.Windows.Forms.Label lblActionsTitle;
        private System.Windows.Forms.Label lblSelectPrompt;
        private System.Windows.Forms.Label lblAssignTech;
        private System.Windows.Forms.ComboBox cmbTechnician;
        private System.Windows.Forms.Button btnAssignTech;
        private System.Windows.Forms.Button btnMarkCompleted;
        private System.Windows.Forms.Label lblPostpone;
        private System.Windows.Forms.ComboBox cmbNewStatus;
        private System.Windows.Forms.Button btnUpdateStatus;

        private System.Windows.Forms.Button btnOpenAddDialog;

        private System.Windows.Forms.Label lblDetailLocation;
        private System.Windows.Forms.Label lblDetailIssueType;
        private System.Windows.Forms.Label lblDetailPriority;
        private System.Windows.Forms.Label lblDetailTech;
        private System.Windows.Forms.Label lblDetailStatus;
        private System.Windows.Forms.Label lblDetailDescTitle;
        private System.Windows.Forms.TextBox txtDetailDesc;
    }
}
