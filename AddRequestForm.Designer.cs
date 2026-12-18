using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    partial class AddRequestForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.chkOutOfOrder = new System.Windows.Forms.CheckBox();
            this.numLaborCost = new System.Windows.Forms.NumericUpDown();
            this.lblLaborCost = new System.Windows.Forms.Label();
            this.cmbAssignTechNew = new System.Windows.Forms.ComboBox();
            this.lblAssignTechNew = new System.Windows.Forms.Label();
            this.rdoExternal = new System.Windows.Forms.RadioButton();
            this.rdoInternal = new System.Windows.Forms.RadioButton();
            this.lblTechType = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.cmbPriority = new System.Windows.Forms.ComboBox();
            this.lblPriority = new System.Windows.Forms.Label();
            this.cmbIssueType = new System.Windows.Forms.ComboBox();
            this.lblIssueType = new System.Windows.Forms.Label();
            this.cmbRoomNo = new System.Windows.Forms.ComboBox();
            this.cmbLocationType = new System.Windows.Forms.ComboBox();
            this.lblRoomNo = new System.Windows.Forms.Label();
            this.lblNewRequestTitle = new System.Windows.Forms.Label();
            this.pnlCosts = new System.Windows.Forms.Panel();
            this.lblCostTotal = new System.Windows.Forms.Label();
            this.btnAddCost = new System.Windows.Forms.Button();
            this.numCostPrice = new System.Windows.Forms.NumericUpDown();
            this.numCostQty = new System.Windows.Forms.NumericUpDown();
            this.txtCostDesc = new System.Windows.Forms.TextBox();
            this.cmbCostType = new System.Windows.Forms.ComboBox();
            this.dgvCosts = new System.Windows.Forms.DataGridView();
            this.lblCostsTitle = new System.Windows.Forms.Label();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLaborCost)).BeginInit();
            this.pnlCosts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCosts)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.Color.White;
            this.pnlMain.Controls.Add(this.chkOutOfOrder);
            this.pnlMain.Controls.Add(this.numLaborCost);
            this.pnlMain.Controls.Add(this.lblLaborCost);
            this.pnlMain.Controls.Add(this.cmbAssignTechNew);
            this.pnlMain.Controls.Add(this.lblAssignTechNew);
            this.pnlMain.Controls.Add(this.rdoExternal);
            this.pnlMain.Controls.Add(this.rdoInternal);
            this.pnlMain.Controls.Add(this.lblTechType);
            this.pnlMain.Controls.Add(this.txtDescription);
            this.pnlMain.Controls.Add(this.lblDescription);
            this.pnlMain.Controls.Add(this.cmbPriority);
            this.pnlMain.Controls.Add(this.lblPriority);
            this.pnlMain.Controls.Add(this.cmbIssueType);
            this.pnlMain.Controls.Add(this.lblIssueType);
            this.pnlMain.Controls.Add(this.cmbRoomNo);
            this.pnlMain.Controls.Add(this.cmbLocationType);
            this.pnlMain.Controls.Add(this.lblRoomNo);
            this.pnlMain.Controls.Add(this.lblNewRequestTitle);
            this.pnlMain.Location = new System.Drawing.Point(16, 16);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(392, 400);
            this.pnlMain.TabIndex = 0;
            // 
            // chkOutOfOrder
            // 
            this.chkOutOfOrder.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.chkOutOfOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.chkOutOfOrder.Location = new System.Drawing.Point(16, 328);
            this.chkOutOfOrder.Name = "chkOutOfOrder";
            this.chkOutOfOrder.Size = new System.Drawing.Size(360, 24);
            this.chkOutOfOrder.TabIndex = 8;
            this.chkOutOfOrder.Text = "وضع الغرفة خارج الخدمة الفورية (OOO)";
            this.chkOutOfOrder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkOutOfOrder.UseVisualStyleBackColor = true;
            // 
            // numLaborCost
            // 
            this.numLaborCost.DecimalPlaces = 2;
            this.numLaborCost.Font = new System.Drawing.Font("Cairo", 9F);
            this.numLaborCost.Location = new System.Drawing.Point(16, 287);
            this.numLaborCost.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numLaborCost.Name = "numLaborCost";
            this.numLaborCost.Size = new System.Drawing.Size(260, 36);
            this.numLaborCost.TabIndex = 7;
            // 
            // lblLaborCost
            // 
            this.lblLaborCost.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblLaborCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblLaborCost.Location = new System.Drawing.Point(282, 290);
            this.lblLaborCost.Name = "lblLaborCost";
            this.lblLaborCost.Size = new System.Drawing.Size(94, 20);
            this.lblLaborCost.TabIndex = 9;
            this.lblLaborCost.Text = "أجر العمالة";
            this.lblLaborCost.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbAssignTechNew
            // 
            this.cmbAssignTechNew.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAssignTechNew.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbAssignTechNew.Location = new System.Drawing.Point(16, 251);
            this.cmbAssignTechNew.Name = "cmbAssignTechNew";
            this.cmbAssignTechNew.Size = new System.Drawing.Size(260, 37);
            this.cmbAssignTechNew.TabIndex = 6;
            // 
            // lblAssignTechNew
            // 
            this.lblAssignTechNew.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblAssignTechNew.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblAssignTechNew.Location = new System.Drawing.Point(282, 254);
            this.lblAssignTechNew.Name = "lblAssignTechNew";
            this.lblAssignTechNew.Size = new System.Drawing.Size(94, 20);
            this.lblAssignTechNew.TabIndex = 10;
            this.lblAssignTechNew.Text = "الفني المعين";
            this.lblAssignTechNew.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rdoExternal
            // 
            this.rdoExternal.Font = new System.Drawing.Font("Cairo", 8.5F, System.Drawing.FontStyle.Bold);
            this.rdoExternal.Location = new System.Drawing.Point(16, 215);
            this.rdoExternal.Name = "rdoExternal";
            this.rdoExternal.Size = new System.Drawing.Size(126, 24);
            this.rdoExternal.TabIndex = 5;
            this.rdoExternal.TabStop = true;
            this.rdoExternal.Text = "فني خارجي";
            this.rdoExternal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rdoExternal.UseVisualStyleBackColor = true;
            // 
            // rdoInternal
            // 
            this.rdoInternal.Font = new System.Drawing.Font("Cairo", 8.5F, System.Drawing.FontStyle.Bold);
            this.rdoInternal.Location = new System.Drawing.Point(150, 215);
            this.rdoInternal.Name = "rdoInternal";
            this.rdoInternal.Size = new System.Drawing.Size(126, 24);
            this.rdoInternal.TabIndex = 4;
            this.rdoInternal.TabStop = true;
            this.rdoInternal.Text = "فني داخلي";
            this.rdoInternal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.rdoInternal.UseVisualStyleBackColor = true;
            // 
            // lblTechType
            // 
            this.lblTechType.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblTechType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblTechType.Location = new System.Drawing.Point(280, 219);
            this.lblTechType.Name = "lblTechType";
            this.lblTechType.Size = new System.Drawing.Size(94, 20);
            this.lblTechType.TabIndex = 11;
            this.lblTechType.Text = "نوع الفني";
            this.lblTechType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDescription
            // 
            this.txtDescription.Font = new System.Drawing.Font("Cairo", 9F);
            this.txtDescription.Location = new System.Drawing.Point(16, 153);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtDescription.Size = new System.Drawing.Size(260, 56);
            this.txtDescription.TabIndex = 3;
            this.txtDescription.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblDescription.Location = new System.Drawing.Point(282, 156);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(94, 20);
            this.lblDescription.TabIndex = 12;
            this.lblDescription.Text = "وصف التفاصيل";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPriority
            // 
            this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPriority.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbPriority.Location = new System.Drawing.Point(16, 117);
            this.cmbPriority.Name = "cmbPriority";
            this.cmbPriority.Size = new System.Drawing.Size(260, 37);
            this.cmbPriority.TabIndex = 2;
            // 
            // lblPriority
            // 
            this.lblPriority.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblPriority.Location = new System.Drawing.Point(282, 120);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(94, 20);
            this.lblPriority.TabIndex = 13;
            this.lblPriority.Text = "الأولوية";
            this.lblPriority.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbIssueType
            // 
            this.cmbIssueType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIssueType.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbIssueType.Location = new System.Drawing.Point(16, 81);
            this.cmbIssueType.Name = "cmbIssueType";
            this.cmbIssueType.Size = new System.Drawing.Size(260, 37);
            this.cmbIssueType.TabIndex = 1;
            // 
            // lblIssueType
            // 
            this.lblIssueType.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblIssueType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblIssueType.Location = new System.Drawing.Point(282, 84);
            this.lblIssueType.Name = "lblIssueType";
            this.lblIssueType.Size = new System.Drawing.Size(94, 20);
            this.lblIssueType.TabIndex = 14;
            this.lblIssueType.Text = "نوع العطل";
            this.lblIssueType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbRoomNo
            // 
            this.cmbRoomNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomNo.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbRoomNo.Location = new System.Drawing.Point(16, 45);
            this.cmbRoomNo.Name = "cmbRoomNo";
            this.cmbRoomNo.Size = new System.Drawing.Size(110, 37);
            this.cmbRoomNo.TabIndex = 0;
            // 
            // cmbLocationType
            // 
            this.cmbLocationType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLocationType.Font = new System.Drawing.Font("Cairo", 9F);
            this.cmbLocationType.Location = new System.Drawing.Point(132, 45);
            this.cmbLocationType.Name = "cmbLocationType";
            this.cmbLocationType.Size = new System.Drawing.Size(144, 37);
            this.cmbLocationType.TabIndex = 9;
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.lblRoomNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(90)))), ((int)(((byte)(100)))));
            this.lblRoomNo.Location = new System.Drawing.Point(282, 48);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.Size = new System.Drawing.Size(94, 20);
            this.lblRoomNo.TabIndex = 15;
            this.lblRoomNo.Text = "مكان العطل";
            this.lblRoomNo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblNewRequestTitle
            // 
            this.lblNewRequestTitle.Font = new System.Drawing.Font("Cairo", 12F, System.Drawing.FontStyle.Bold);
            this.lblNewRequestTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(145)))), ((int)(((byte)(155)))));
            this.lblNewRequestTitle.Location = new System.Drawing.Point(16, 10);
            this.lblNewRequestTitle.Name = "lblNewRequestTitle";
            this.lblNewRequestTitle.Size = new System.Drawing.Size(360, 26);
            this.lblNewRequestTitle.TabIndex = 16;
            this.lblNewRequestTitle.Text = "تسجيل طلب صيانة فندقية جديد";
            this.lblNewRequestTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCosts
            // 
            this.pnlCosts.BackColor = System.Drawing.Color.White;
            this.pnlCosts.Controls.Add(this.lblCostTotal);
            this.pnlCosts.Controls.Add(this.btnAddCost);
            this.pnlCosts.Controls.Add(this.numCostPrice);
            this.pnlCosts.Controls.Add(this.numCostQty);
            this.pnlCosts.Controls.Add(this.txtCostDesc);
            this.pnlCosts.Controls.Add(this.cmbCostType);
            this.pnlCosts.Controls.Add(this.dgvCosts);
            this.pnlCosts.Controls.Add(this.lblCostsTitle);
            this.pnlCosts.Location = new System.Drawing.Point(16, 424);
            this.pnlCosts.Name = "pnlCosts";
            this.pnlCosts.Size = new System.Drawing.Size(392, 240);
            this.pnlCosts.TabIndex = 1;
            // 
            // lblCostTotal
            // 
            this.lblCostTotal.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.lblCostTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(145)))), ((int)(((byte)(155)))));
            this.lblCostTotal.Location = new System.Drawing.Point(16, 206);
            this.lblCostTotal.Name = "lblCostTotal";
            this.lblCostTotal.Size = new System.Drawing.Size(360, 24);
            this.lblCostTotal.TabIndex = 0;
            this.lblCostTotal.Text = "إجمالي تكاليف الطلب: 0.00 د.ل";
            this.lblCostTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnAddCost
            // 
            this.btnAddCost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(145)))), ((int)(((byte)(155)))));
            this.btnAddCost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCost.FlatAppearance.BorderSize = 0;
            this.btnAddCost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCost.Font = new System.Drawing.Font("Cairo", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddCost.ForeColor = System.Drawing.Color.White;
            this.btnAddCost.Location = new System.Drawing.Point(16, 172);
            this.btnAddCost.Name = "btnAddCost";
            this.btnAddCost.Size = new System.Drawing.Size(360, 28);
            this.btnAddCost.TabIndex = 5;
            this.btnAddCost.Text = "➕ إضافة مادة / قطعة";
            this.btnAddCost.UseVisualStyleBackColor = false;
            // 
            // numCostPrice
            // 
            this.numCostPrice.DecimalPlaces = 2;
            this.numCostPrice.Font = new System.Drawing.Font("Cairo", 8.5F);
            this.numCostPrice.Location = new System.Drawing.Point(16, 136);
            this.numCostPrice.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numCostPrice.Name = "numCostPrice";
            this.numCostPrice.Size = new System.Drawing.Size(76, 34);
            this.numCostPrice.TabIndex = 4;
            // 
            // numCostQty
            // 
            this.numCostQty.Font = new System.Drawing.Font("Cairo", 8.5F);
            this.numCostQty.Location = new System.Drawing.Point(98, 136);
            this.numCostQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCostQty.Name = "numCostQty";
            this.numCostQty.Size = new System.Drawing.Size(56, 34);
            this.numCostQty.TabIndex = 3;
            this.numCostQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtCostDesc
            // 
            this.txtCostDesc.Font = new System.Drawing.Font("Cairo", 8.5F);
            this.txtCostDesc.Location = new System.Drawing.Point(160, 136);
            this.txtCostDesc.Name = "txtCostDesc";
            this.txtCostDesc.Size = new System.Drawing.Size(144, 34);
            this.txtCostDesc.TabIndex = 2;
            this.txtCostDesc.Text = "البيان";
            this.txtCostDesc.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // cmbCostType
            // 
            this.cmbCostType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCostType.Font = new System.Drawing.Font("Cairo", 8.5F);
            this.cmbCostType.Items.AddRange(new object[] {
            "مواد",
            "أخرى"});
            this.cmbCostType.Location = new System.Drawing.Point(310, 136);
            this.cmbCostType.Name = "cmbCostType";
            this.cmbCostType.Size = new System.Drawing.Size(66, 34);
            this.cmbCostType.TabIndex = 1;
            // 
            // dgvCosts
            // 
            this.dgvCosts.AllowUserToAddRows = false;
            this.dgvCosts.AllowUserToDeleteRows = false;
            this.dgvCosts.AllowUserToResizeRows = false;
            this.dgvCosts.BackgroundColor = System.Drawing.Color.White;
            this.dgvCosts.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCosts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(150)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cairo", 9.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCosts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCosts.ColumnHeadersHeight = 36;
            this.dgvCosts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Cairo", 8.5F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(245)))), ((int)(((byte)(225)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCosts.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCosts.EnableHeadersVisualStyles = false;
            this.dgvCosts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(243)))));
            this.dgvCosts.Location = new System.Drawing.Point(16, 32);
            this.dgvCosts.MultiSelect = false;
            this.dgvCosts.Name = "dgvCosts";
            this.dgvCosts.ReadOnly = true;
            this.dgvCosts.RowHeadersVisible = false;
            this.dgvCosts.RowHeadersWidth = 51;
            this.dgvCosts.RowTemplate.Height = 30;
            this.dgvCosts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCosts.Size = new System.Drawing.Size(360, 96);
            this.dgvCosts.TabIndex = 0;
            // 
            // lblCostsTitle
            // 
            this.lblCostsTitle.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCostsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(145)))), ((int)(((byte)(155)))));
            this.lblCostsTitle.Location = new System.Drawing.Point(16, 6);
            this.lblCostsTitle.Name = "lblCostsTitle";
            this.lblCostsTitle.Size = new System.Drawing.Size(360, 22);
            this.lblCostsTitle.TabIndex = 6;
            this.lblCostsTitle.Text = "💰 بنود المواد وقطع الغيار المضافة";
            this.lblCostsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSubmit
            // 
            this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(145)))), ((int)(((byte)(155)))));
            this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.ForeColor = System.Drawing.Color.White;
            this.btnSubmit.Location = new System.Drawing.Point(216, 680);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(192, 38);
            this.btnSubmit.TabIndex = 2;
            this.btnSubmit.Text = "حفظ وإرسال الطلب";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(195)))), ((int)(((byte)(199)))));
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(62)))), ((int)(((byte)(80)))));
            this.btnCancel.Location = new System.Drawing.Point(16, 680);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(184, 38);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "إلغاء";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // AddRequestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(239)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(448, 735);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.pnlCosts);
            this.Controls.Add(this.pnlMain);
            this.Font = new System.Drawing.Font("Cairo", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddRequestForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تسجيل بلاغ صيانة جديد";
            this.Load += new System.EventHandler(this.AddRequestForm_Load);
            this.pnlMain.ResumeLayout(false);
            this.pnlMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLaborCost)).EndInit();
            this.pnlCosts.ResumeLayout(false);
            this.pnlCosts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCostPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCostQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCosts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Label lblNewRequestTitle;
        private System.Windows.Forms.Label lblRoomNo;
        private System.Windows.Forms.ComboBox cmbRoomNo;
        private System.Windows.Forms.ComboBox cmbLocationType;
        private System.Windows.Forms.Label lblIssueType;
        private System.Windows.Forms.ComboBox cmbIssueType;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.ComboBox cmbPriority;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblTechType;
        private System.Windows.Forms.RadioButton rdoInternal;
        private System.Windows.Forms.RadioButton rdoExternal;
        private System.Windows.Forms.Label lblAssignTechNew;
        private System.Windows.Forms.ComboBox cmbAssignTechNew;
        private System.Windows.Forms.Label lblLaborCost;
        private System.Windows.Forms.NumericUpDown numLaborCost;
        private System.Windows.Forms.CheckBox chkOutOfOrder;

        private System.Windows.Forms.Panel pnlCosts;
        private System.Windows.Forms.Label lblCostsTitle;
        private System.Windows.Forms.DataGridView dgvCosts;
        private System.Windows.Forms.ComboBox cmbCostType;
        private System.Windows.Forms.TextBox txtCostDesc;
        private System.Windows.Forms.NumericUpDown numCostQty;
        private System.Windows.Forms.NumericUpDown numCostPrice;
        private System.Windows.Forms.Button btnAddCost;
        private System.Windows.Forms.Label lblCostTotal;

        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnCancel;
    }
}
