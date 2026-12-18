using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    partial class TechniciansManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            this.SuspendLayout();
            // 
            // TechniciansManagementForm
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "TechniciansManagementForm";
            this.Load += new System.EventHandler(this.TechniciansManagementForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        // Form elements
        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private TableLayoutPanel tlpLayout;
        private Panel pnlLeftInputs;
        private Panel pnlRightGrid;

        private DataGridView dgvTechs;

        // Input controls
        private TextBox txtPassport;
        private TextBox txtName;
        private TextBox txtPhone;
        private ComboBox cmbSpecialization;
        private Button btnSave;
        private Button btnDelete;
        private Button btnCancel;
    }
}
