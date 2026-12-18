namespace HotelManagementSystem
{
    partial class BookingsListForm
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnNewBooking = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlGridContainer = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this.ColRef = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColIn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNights = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRooms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGuests = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.pnlDetailsCard = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlGridContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.pnlStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.pnlHeader.Controls.Add(this.btnNewBooking);
            this.pnlHeader.Controls.Add(this.txtSearch);
            this.pnlHeader.Controls.Add(this.lblSearch);
            this.pnlHeader.Controls.Add(this.lblHeader);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 75);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
            // 
            // btnNewBooking
            // 
            this.btnNewBooking.BackColor = System.Drawing.Color.White;
            this.btnNewBooking.FlatAppearance.BorderSize = 0;
            this.btnNewBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewBooking.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnNewBooking.ForeColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.btnNewBooking.Location = new System.Drawing.Point(20, 16);
            this.btnNewBooking.Name = "btnNewBooking";
            this.btnNewBooking.Size = new System.Drawing.Size(180, 42);
            this.btnNewBooking.TabIndex = 1;
            this.btnNewBooking.Text = "➕ إضافة حجز جديد";
            this.btnNewBooking.UseVisualStyleBackColor = false;
            this.btnNewBooking.Click += new System.EventHandler(this.btnNewBooking_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Cairo", 10.5F);
            this.txtSearch.Location = new System.Drawing.Point(220, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 31);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // lblSearch
            // 
            this.lblSearch.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.White;
            this.lblSearch.Location = new System.Drawing.Point(480, 24);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(240, 25);
            this.lblSearch.TabIndex = 3;
            this.lblSearch.Text = "🔍 ابحث برقم الحجز أو جواز السفر";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeader
            // 
            this.lblHeader.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeader.Font = new System.Drawing.Font("Cairo", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(730, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(450, 35);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "🏨 لوحة التحكم وإدارة الحجوزات الفندقية";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlGridContainer);
            this.pnlMain.Controls.Add(this.pnlDetailsCard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 75);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMain.Size = new System.Drawing.Size(1200, 675);
            this.pnlMain.TabIndex = 1;
            // 
            // pnlGridContainer
            // 
            this.pnlGridContainer.Controls.Add(this._grid);
            this.pnlGridContainer.Controls.Add(this.pnlStats);
            this.pnlGridContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridContainer.Location = new System.Drawing.Point(400, 20);
            this.pnlGridContainer.Name = "pnlGridContainer";
            this.pnlGridContainer.Size = new System.Drawing.Size(780, 635);
            this.pnlGridContainer.TabIndex = 1;
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(240, 243, 248);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(54, 150, 252);
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(54, 150, 252);
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this._grid.ColumnHeadersHeight = 46;
            this._grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColRef,
            this.ColIn,
            this.ColOut,
            this.ColNights,
            this.ColRooms,
            this.ColGuests,
            this.ColTotal});
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Cairo", 10F);
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle9;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._grid.Location = new System.Drawing.Point(0, 0);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowHeadersWidth = 51;
            this._grid.RowTemplate.Height = 42;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(780, 585);
            this._grid.TabIndex = 0;
            this._grid.SelectionChanged += new System.EventHandler(this._grid_SelectionChanged);
            // 
            // ColRef
            // 
            this.ColRef.HeaderText = "رقم المرجع";
            this.ColRef.MinimumWidth = 6;
            this.ColRef.Name = "ColRef";
            this.ColRef.ReadOnly = true;
            // 
            // ColIn
            // 
            this.ColIn.HeaderText = "تاريخ الوصول";
            this.ColIn.MinimumWidth = 6;
            this.ColIn.Name = "ColIn";
            this.ColIn.ReadOnly = true;
            // 
            // ColOut
            // 
            this.ColOut.HeaderText = "تاريخ المغادرة";
            this.ColOut.MinimumWidth = 6;
            this.ColOut.Name = "ColOut";
            this.ColOut.ReadOnly = true;
            // 
            // ColNights
            // 
            this.ColNights.HeaderText = "الليالي";
            this.ColNights.MinimumWidth = 6;
            this.ColNights.Name = "ColNights";
            this.ColNights.ReadOnly = true;
            // 
            // ColRooms
            // 
            this.ColRooms.HeaderText = "الغرف";
            this.ColRooms.MinimumWidth = 6;
            this.ColRooms.Name = "ColRooms";
            this.ColRooms.ReadOnly = true;
            // 
            // ColGuests
            // 
            this.ColGuests.HeaderText = "النزلاء";
            this.ColGuests.MinimumWidth = 6;
            this.ColGuests.Name = "ColGuests";
            this.ColGuests.ReadOnly = true;
            // 
            // ColTotal
            // 
            this.ColTotal.HeaderText = "الإجمالي (د.ل)";
            this.ColTotal.MinimumWidth = 6;
            this.ColTotal.Name = "ColTotal";
            this.ColTotal.ReadOnly = true;
            // 
            // pnlStats
            // 
            this.pnlStats.Controls.Add(this.lblStats);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStats.Location = new System.Drawing.Point(0, 585);
            this.pnlStats.Name = "pnlStats";
            this.pnlStats.Size = new System.Drawing.Size(780, 50);
            this.pnlStats.TabIndex = 1;
            // 
            // pnlDetailsCard
            // 
            this.pnlDetailsCard.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDetailsCard.Location = new System.Drawing.Point(20, 20);
            this.pnlDetailsCard.Name = "pnlDetailsCard";
            this.pnlDetailsCard.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlDetailsCard.Size = new System.Drawing.Size(380, 635);
            this.pnlDetailsCard.TabIndex = 0;
            this.pnlDetailsCard.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDetailsCard_Paint);
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStats.Font = new System.Drawing.Font("Cairo", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStats.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblStats.Location = new System.Drawing.Point(0, 0);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(780, 50);
            this.lblStats.TabIndex = 0;
            this.lblStats.Text = "إحصائيات الإشغال والحجوزات الكلية";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // BookingsListForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "BookingsListForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إدارة الحجوزات الفندقية";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.pnlGridContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.pnlStats.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnNewBooking;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlGridContainer;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Panel pnlDetailsCard;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRef;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColIn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOut;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNights;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRooms;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGuests;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTotal;
        private System.Windows.Forms.Label lblStats;
    }
}
