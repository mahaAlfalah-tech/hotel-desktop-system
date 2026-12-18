namespace HotelManagementSystem
{
    partial class BookingWizardForm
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
            this.pnlStepBar = new System.Windows.Forms.Panel();
            this.lblStepTitle = new System.Windows.Forms.Label();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrev = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.mainScroll1 = new System.Windows.Forms.Panel();
            this.cardStep1 = new System.Windows.Forms.Panel();
            this.dtIn = new System.Windows.Forms.DateTimePicker();
            this.lblDtIn = new System.Windows.Forms.Label();
            this.dtOut = new System.Windows.Forms.DateTimePicker();
            this.lblDtOut = new System.Windows.Forms.Label();
            this.numRooms = new System.Windows.Forms.NumericUpDown();
            this.lblNumRooms = new System.Windows.Forms.Label();
            this.lblTitleStep1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.pnlBottom.SuspendLayout();
            this.panel1.SuspendLayout();
            this.mainScroll1.SuspendLayout();
            this.cardStep1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRooms)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlStepBar
            // 
            this.pnlStepBar.BackColor = System.Drawing.Color.White;
            this.pnlStepBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStepBar.Location = new System.Drawing.Point(0, 0);
            this.pnlStepBar.Name = "pnlStepBar";
            this.pnlStepBar.Size = new System.Drawing.Size(1024, 65);
            this.pnlStepBar.TabIndex = 0;
            this.pnlStepBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlStepBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlStepBar_Paint);
            // 
            // lblStepTitle
            // 
            this.lblStepTitle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStepTitle.Font = new System.Drawing.Font("Cairo", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblStepTitle.ForeColor = System.Drawing.Color.Black;
            this.lblStepTitle.Location = new System.Drawing.Point(20, 75);
            this.lblStepTitle.Name = "lblStepTitle";
            this.lblStepTitle.Size = new System.Drawing.Size(960, 30);
            this.lblStepTitle.TabIndex = 1;
            this.lblStepTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblStepTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.btnNext);
            this.pnlBottom.Controls.Add(this.btnPrev);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 635);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1024, 65);
            this.pnlBottom.TabIndex = 2;
            this.pnlBottom.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlBottom_Paint);
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Black;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(20, 12);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(130, 38);
            this.btnNext.TabIndex = 0;
            this.btnNext.Text = "التالي  ←";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.BtnNext_Click);
            // 
            // btnPrev
            // 
            this.btnPrev.BackColor = System.Drawing.Color.White;
            this.btnPrev.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrev.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.btnPrev.ForeColor = System.Drawing.Color.Black;
            this.btnPrev.Location = new System.Drawing.Point(165, 12);
            this.btnPrev.Name = "btnPrev";
            this.btnPrev.Size = new System.Drawing.Size(130, 38);
            this.btnPrev.TabIndex = 1;
            this.btnPrev.Text = "→  السابق";
            this.btnPrev.UseVisualStyleBackColor = false;
            this.btnPrev.Click += new System.EventHandler(this.btnPrev_Click);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.mainScroll1);
            this.panel1.Location = new System.Drawing.Point(20, 115);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(965, 480);
            this.panel1.TabIndex = 3;
            // 
            // mainScroll1
            // 
            this.mainScroll1.AutoScroll = true;
            this.mainScroll1.Controls.Add(this.cardStep1);
            this.mainScroll1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainScroll1.Location = new System.Drawing.Point(0, 0);
            this.mainScroll1.Name = "mainScroll1";
            this.mainScroll1.Size = new System.Drawing.Size(965, 480);
            this.mainScroll1.TabIndex = 0;
            // 
            // cardStep1
            // 
            this.cardStep1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardStep1.BackColor = System.Drawing.Color.White;
            this.cardStep1.Controls.Add(this.dtIn);
            this.cardStep1.Controls.Add(this.lblDtIn);
            this.cardStep1.Controls.Add(this.dtOut);
            this.cardStep1.Controls.Add(this.lblDtOut);
            this.cardStep1.Controls.Add(this.numRooms);
            this.cardStep1.Controls.Add(this.lblNumRooms);
            this.cardStep1.Controls.Add(this.lblTitleStep1);
            this.cardStep1.Location = new System.Drawing.Point(15, 10);
            this.cardStep1.Name = "cardStep1";
            this.cardStep1.Size = new System.Drawing.Size(920, 172);
            this.cardStep1.TabIndex = 0;
            this.cardStep1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cardStep1.Paint += new System.Windows.Forms.PaintEventHandler(this.cardStep1_Paint);
            // 
            // dtIn
            // 
            this.dtIn.Font = new System.Drawing.Font("Cairo", 10F);
            this.dtIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtIn.Location = new System.Drawing.Point(632, 111);
            this.dtIn.Name = "dtIn";
            this.dtIn.Size = new System.Drawing.Size(240, 30);
            this.dtIn.TabIndex = 2;
            this.dtIn.ValueChanged += new System.EventHandler(this.dtIn_ValueChanged);
            // 
            // lblDtIn
            // 
            this.lblDtIn.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.lblDtIn.ForeColor = System.Drawing.Color.Black;
            this.lblDtIn.Location = new System.Drawing.Point(718, 71);
            this.lblDtIn.Name = "lblDtIn";
            this.lblDtIn.Size = new System.Drawing.Size(158, 22);
            this.lblDtIn.TabIndex = 1;
            this.lblDtIn.Text = "تاريخ الوصول للنزلاء";
            this.lblDtIn.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDtIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dtOut
            // 
            this.dtOut.Font = new System.Drawing.Font("Cairo", 10F);
            this.dtOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtOut.Location = new System.Drawing.Point(332, 111);
            this.dtOut.Name = "dtOut";
            this.dtOut.Size = new System.Drawing.Size(240, 30);
            this.dtOut.TabIndex = 4;
            this.dtOut.ValueChanged += new System.EventHandler(this.dtOut_ValueChanged);
            // 
            // lblDtOut
            // 
            this.lblDtOut.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.lblDtOut.ForeColor = System.Drawing.Color.Black;
            this.lblDtOut.Location = new System.Drawing.Point(412, 71);
            this.lblDtOut.Name = "lblDtOut";
            this.lblDtOut.Size = new System.Drawing.Size(176, 22);
            this.lblDtOut.TabIndex = 3;
            this.lblDtOut.Text = "تاريخ المغادرة الفعلي";
            this.lblDtOut.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDtOut.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // numRooms
            // 
            this.numRooms.Font = new System.Drawing.Font("Cairo", 10F);
            this.numRooms.Location = new System.Drawing.Point(32, 111);
            this.numRooms.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numRooms.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRooms.Name = "numRooms";
            this.numRooms.Size = new System.Drawing.Size(240, 30);
            this.numRooms.TabIndex = 6;
            this.numRooms.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRooms.ValueChanged += new System.EventHandler(this.numRooms_ValueChanged);
            // 
            // lblNumRooms
            // 
            this.lblNumRooms.Font = new System.Drawing.Font("Cairo", 10F, System.Drawing.FontStyle.Bold);
            this.lblNumRooms.ForeColor = System.Drawing.Color.Black;
            this.lblNumRooms.Location = new System.Drawing.Point(122, 71);
            this.lblNumRooms.Name = "lblNumRooms";
            this.lblNumRooms.Size = new System.Drawing.Size(160, 22);
            this.lblNumRooms.TabIndex = 7;
            this.lblNumRooms.Text = "عدد الغرف المطلوبة";
            this.lblNumRooms.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblNumRooms.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTitleStep1
            // 
            this.lblTitleStep1.Font = new System.Drawing.Font("Cairo", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTitleStep1.ForeColor = System.Drawing.Color.Black;
            this.lblTitleStep1.Location = new System.Drawing.Point(536, 10);
            this.lblTitleStep1.Name = "lblTitleStep1";
            this.lblTitleStep1.Size = new System.Drawing.Size(371, 44);
            this.lblTitleStep1.TabIndex = 0;
            this.lblTitleStep1.Text = "تحديد فترة الحجز وحجم الغرف المطلوبة ";
            this.lblTitleStep1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblTitleStep1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.Location = new System.Drawing.Point(20, 115);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(965, 480);
            this.panel2.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel3.Location = new System.Drawing.Point(20, 115);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(965, 480);
            this.panel3.TabIndex = 5;
            // 
            // panel4
            // 
            this.panel4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel4.Location = new System.Drawing.Point(20, 115);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(965, 480);
            this.panel4.TabIndex = 6;
            // 
            // panel5
            // 
            this.panel5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel5.Location = new System.Drawing.Point(20, 115);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(965, 480);
            this.panel5.TabIndex = 7;
            // 
            // panel6
            // 
            this.panel6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel6.Location = new System.Drawing.Point(20, 115);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(965, 480);
            this.panel6.TabIndex = 8;
            // 
            // BookingWizardForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);
            this.ClientSize = new System.Drawing.Size(1024, 700);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.lblStepTitle);
            this.Controls.Add(this.pnlStepBar);
            this.Controls.Add(this.pnlBottom);
            this.Font = new System.Drawing.Font("Cairo", 10F);
            this.Name = "BookingWizardForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.pnlBottom.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.mainScroll1.ResumeLayout(false);
            this.cardStep1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numRooms)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlStepBar;
        private System.Windows.Forms.Label lblStepTitle;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel mainScroll1;
        private System.Windows.Forms.Panel cardStep1;
        private System.Windows.Forms.Label lblTitleStep1;
        private System.Windows.Forms.DateTimePicker dtIn;
        private System.Windows.Forms.Label lblDtIn;
        private System.Windows.Forms.DateTimePicker dtOut;
        private System.Windows.Forms.Label lblDtOut;
        private System.Windows.Forms.NumericUpDown numRooms;
        private System.Windows.Forms.Label lblNumRooms;
    }
}
