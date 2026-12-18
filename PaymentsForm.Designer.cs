using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    partial class PaymentsForm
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
            // PaymentsForm
            // 
            this.ClientSize = new System.Drawing.Size(331, 253);
            this.Name = "PaymentsForm";
            this.ResumeLayout(false);

        }

        #endregion

        // Main panels
        private Panel pnlHeader;
        private Label lblHeader;
        private Panel pnlFilters;
        private Panel pnlMain;
        private Panel panelInputs;
        private DataGridView dgvPayments;

        // Filter controls
        private DateTimePicker dtFilterDate;
        private CheckBox chkEnableDateFilter;
        private TextBox txtSearch;
        private Label lblSearch;

        // Sidebar input textboxes
        private TextBox txtBookingRef;
        private TextBox txtGuestName;
        private TextBox txtRoomNumber;
        private TextBox txtTotalAmount;
        private TextBox txtCreatedAt;
        private TextBox txtCreatedBy;
        private Label lblPaymentStatus;
        private Button btnPrintFullInvoice;
    }
}
