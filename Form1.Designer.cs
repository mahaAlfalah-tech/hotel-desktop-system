namespace HotelManagementSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // ─── الـ Panels الأساسية للواجهة ──────────────────────────────────
        internal System.Windows.Forms.Panel sidebarPanel;
        internal System.Windows.Forms.Panel mainContainerPanel;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.sidebarPanel       = new System.Windows.Forms.Panel();
            this.mainContainerPanel = new System.Windows.Forms.Panel();
            this.SuspendLayout();

            // ── sidebarPanel ──────────────────────────────────────────────
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(21, 145, 155);
            this.sidebarPanel.Dock      = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.Name      = "sidebarPanel";
            this.sidebarPanel.Width     = 260;

            // ── mainContainerPanel ────────────────────────────────────────
            this.mainContainerPanel.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.mainContainerPanel.Name      = "mainContainerPanel";
            this.mainContainerPanel.BackColor = System.Drawing.Color.FromArgb(235, 239, 242);

            // ── Form1 ─────────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1366, 768);
            this.MinimumSize         = new System.Drawing.Size(1200, 700);
            this.Text                = "منظومة إدارة الفندق – Hotel Management System";
            this.Name                = "Form1";
            this.Font                = new System.Drawing.Font("Cairo", 9F);
            this.RightToLeft         = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout   = true;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Controls.Add(this.mainContainerPanel);
            this.Controls.Add(this.sidebarPanel);

            this.ResumeLayout(false);
        }

        #endregion
    }
}
