using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class PaymentsForm : Form
    {
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CTealDark = UITheme.PrimaryDark;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CBorder = UITheme.CardBorder;
        private static readonly Color CSuccess = UITheme.Success;

        private List<BookingResult> _allBookings = new List<BookingResult>();
        private BookingResult _selectedBooking = null;

        public PaymentsForm()
        {
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(dgvPayments);
            UITheme.EnableDoubleBuffer(panelInputs);
            SetupCustomUI();
            ApplyGlobalFontsAndStyles(this);
            UITheme.ApplyFont(this);

            // Wire up logical event handlers (including CellClick so single-row selection always works)
            dgvPayments.SelectionChanged += dgvPayments_SelectionChanged;
            dgvPayments.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    dgvPayments.Rows[e.RowIndex].Selected = true;
                    PopulateSelectedBookingDetails();
                }
            };
            this.Load += async (s, e) => await LoadDataAsync();
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private void ApplyGlobalFontsAndStyles(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Font.Bold)
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Bold);
                    else
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    btn.Font = GetAppFont(btn.Font.Size, FontStyle.Bold);
                }
                else if (c is TextBox txt)
                {
                    txt.Font = GetAppFont(10.5f);
                }
                else if (c is ComboBox cmb)
                {
                    cmb.Font = GetAppFont(10.5f);
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.Font = GetAppFont(10.5f);
                }
                else if (c is CheckBox chk)
                {
                    chk.Font = GetAppFont(10.5f, FontStyle.Bold);
                }

                if (c.HasChildren)
                {
                    ApplyGlobalFontsAndStyles(c);
                }
            }
        }

        private void SetupCustomUI()
        {
            // Main panels initialization
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 75,
                BackColor = CTeal
            };
            lblHeader = new Label
            {
                Text = "💰 إدارة الفواتير والمقبوضات المالية والمدفوعات",
                ForeColor = Color.White,
                Font = GetAppFont(14f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 20, 0),
                RightToLeft = RightToLeft.No // prevent WinForms mirror bug
            };
            pnlHeader.Controls.Add(lblHeader);

            pnlFilters = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };
            pnlFilters.Paint += (s, e) =>
            {
                using (var pen = new Pen(CBorder, 1))
                {
                    e.Graphics.DrawLine(pen, 0, pnlFilters.Height - 1, pnlFilters.Width, pnlFilters.Height - 1);
                }
            };

            pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CBg,
                Padding = new Padding(20)
            };

            panelInputs = new Panel
            {
                Dock = DockStyle.Left,
                Width = 320,
                BackColor = Color.Transparent
            };

            // Custom Styled DataGridView
            dgvPayments = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false,
                GridColor = Color.FromArgb(241, 245, 249),
                MultiSelect = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 42 }
            };

            UITheme.StyleDataGridView(dgvPayments, UITheme.TableHeaderBlue);
            dgvPayments.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvPayments.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Add panels to form
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlFilters);
            this.Controls.Add(pnlHeader);

            pnlMain.Controls.Add(dgvPayments);
            
            // Spacer panel between grid and left inputs card to look absolutely beautiful
            Panel spacer = new Panel { Dock = DockStyle.Left, Width = 20, BackColor = Color.Transparent };
            pnlMain.Controls.Add(spacer);
            pnlMain.Controls.Add(panelInputs);

            // Set Form Properties
            this.Size = new Size(1200, 750);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "الفواتير والدفع";

            // --- Filters Panel Configuration ---
            lblSearch = new Label
            {
                Text = "البحث (رقم الحجز / رقم الجواز)",
                Size = new Size(180, 25),
                Font = GetAppFont(10.5f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No // prevent WinForms mirror bug
            };

            txtSearch = new TextBox
            {
                Size = new Size(200, 32),
                BorderStyle = BorderStyle.FixedSingle,
                RightToLeft = RightToLeft.Yes
            };
            txtSearch.TextChanged += FilterControls_Changed;

            chkEnableDateFilter = new CheckBox
            {
                Text = "فلترة باليوم",
                Size = new Size(120, 25),
                Checked = false
            };
            chkEnableDateFilter.CheckedChanged += (s, e) =>
            {
                dtFilterDate.Enabled = chkEnableDateFilter.Checked;
                LoadData();
            };

            dtFilterDate = new DateTimePicker
            {
                Size = new Size(180, 32),
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            dtFilterDate.ValueChanged += FilterControls_Changed;

            pnlFilters.Controls.Add(lblSearch);
            pnlFilters.Controls.Add(txtSearch);
            pnlFilters.Controls.Add(chkEnableDateFilter);
            pnlFilters.Controls.Add(dtFilterDate);


            // --- Left Sidebar Details Panel (panelInputs) ---
            Panel cardDetails = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };
            panelInputs.Controls.Add(cardDetails);

            cardDetails.Paint += (s, e) => {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, cardDetails.Width, cardDetails.Height), Color.White, 18);
            };

            Label lblDetailsTitle = new Label
            {
                Text = "🔍 التفاصيل والبيانات المالية للحجز",
                Location = new Point(15, 18),
                Size = new Size(295, 25),
                Font = GetAppFont(11.5f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No // prevent WinForms mirror bug
            };
            cardDetails.Controls.Add(lblDetailsTitle);

            int y = 55;
            Action<string, TextBox> addInputRow = (label, txt) =>
            {
                Label lbl = new Label
                {
                    Text = label,
                    Location = new Point(15, y),
                    Size = new Size(290, 22),
                    Font = GetAppFont(9.5f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(75, 85, 99),
                    TextAlign = ContentAlignment.MiddleRight,
                    BackColor = Color.White,
                    RightToLeft = RightToLeft.No // prevent WinForms mirror bug
                };
                
                txt.Location = new Point(15, y + 23);
                txt.Size = new Size(290, 30);
                txt.BackColor = Color.FromArgb(248, 250, 252);
                txt.ForeColor = Color.Black;
                txt.ReadOnly = true;
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.RightToLeft = RightToLeft.Yes;
                
                cardDetails.Controls.Add(lbl);
                cardDetails.Controls.Add(txt);
                
                y += 58;
            };

            txtBookingRef = new TextBox();
            addInputRow("رقم مرجع الحجز", txtBookingRef);

            txtGuestName = new TextBox();
            addInputRow("اسم النزيل الرئيسي", txtGuestName);

            txtRoomNumber = new TextBox();
            addInputRow("رقم الغرفة", txtRoomNumber);

            txtTotalAmount = new TextBox();
            addInputRow("المبلغ الإجمالي للمدفوعات", txtTotalAmount);

            txtCreatedAt = new TextBox();
            addInputRow("تاريخ ووقت المعاملة الحسابية", txtCreatedAt);

            txtCreatedBy = new TextBox();
            addInputRow("الموظف المسؤول (المستلم)", txtCreatedBy);

            // Bold Green Status Text
            lblPaymentStatus = new Label
            {
                Text = "حالة السداد: مدفوع بالكامل (100%)",
                Location = new Point(15, y + 5),
                Size = new Size(290, 30),
                Font = GetAppFont(12.5f, FontStyle.Bold),
                ForeColor = CSuccess,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No // prevent WinForms mirror bug
            };
            cardDetails.Controls.Add(lblPaymentStatus);

            y += 42;

            // Action Button
            btnPrintFullInvoice = new Button
            {
                Text = "🖨️ إصدار وطباعة الفاتورة الكاملة",
                Location = new Point(15, y + 10),
                Size = new Size(290, 48),
                BackColor = CTeal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = GetAppFont(11f, FontStyle.Bold),
                Enabled = false
            };
            btnPrintFullInvoice.FlatAppearance.BorderSize = 0;
            btnPrintFullInvoice.Click += btnPrintFullInvoice_Click;
            cardDetails.Controls.Add(btnPrintFullInvoice);

            // Symmetrical layout alignment responsive handles
            pnlFilters.Resize += (s, e) => AlignFilters();
            AlignFilters();
        }

        private void AlignFilters()
        {
            int w = pnlFilters.Width;
            // Align controls starting from the right (RTL alignment)
            int currentX = w - 20;
            
            // 1. Search Box Label
            currentX -= 170;
            if (lblSearch != null)
            {
                lblSearch.Location = new Point(currentX, 18);
                lblSearch.Size = new Size(170, 25);
            }
            
            // 2. Search Box Input
            currentX -= 185;
            if (txtSearch != null)
            {
                txtSearch.Location = new Point(currentX, 15);
                txtSearch.Size = new Size(180, 32);
            }
            
            currentX -= 40; // Spacer
            
            // 5. CheckBox for date toggle
            currentX -= 105;
            chkEnableDateFilter.Location = new Point(currentX, 18);
            chkEnableDateFilter.Size = new Size(105, 25);
            
            // 6. Datepicker
            currentX -= 135;
            dtFilterDate.Location = new Point(currentX, 15);
            dtFilterDate.Size = new Size(130, 32);
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                _allBookings = await System.Threading.Tasks.Task.Run(() => BookingHistory.All);
            }
            catch
            {
                _allBookings = new List<BookingResult>();
            }
            if (this.IsDisposed) return;
            BindFilteredPayments();
        }

        private void LoadData()
        {
            if (_allBookings == null || _allBookings.Count == 0)
            {
                try { _allBookings = BookingHistory.All; }
                catch { _allBookings = new List<BookingResult>(); }
            }
            BindFilteredPayments();
        }

        private void BindFilteredPayments()
        {
            // Apply Filters in-memory
            var filtered = _allBookings.AsEnumerable();

            // 1. Text Search Filter (BookingRef or Guest PassportNumber)
            if (txtSearch != null)
            {
                string search = txtSearch.Text.Trim();
                if (!string.IsNullOrEmpty(search))
                {
                    filtered = filtered.Where(b => 
                        b.BookingRef.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        b.Rooms.Any(r => r.Guests.Any(g => g.DocNumber.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0))
                    );
                }
            }

            // 3. Date Filter
            if (chkEnableDateFilter.Checked)
            {
                DateTime day = dtFilterDate.Value.Date;
                filtered = filtered.Where(b => b.CreatedAt.Date == day);
            }

            var list = filtered.ToList();

            // Fill Grid
            dgvPayments.Columns.Clear();
            dgvPayments.Columns.Add("BookingRef", "رقم الحجز");
            dgvPayments.Columns.Add("GuestName", "اسم النزيل");
            dgvPayments.Columns.Add("RoomNumber", "رقم الغرفة");
            dgvPayments.Columns.Add("TotalAmount", "إجمالي السعر");

            foreach (var b in list)
            {
                string mainGuest = b.Rooms.FirstOrDefault()?.Guests.FirstOrDefault()?.FullName ?? "نزيل مجهول";
                string roomNoStr = string.Join("، ", b.Rooms.Select(r => r.RoomNumber.ToString()));

                dgvPayments.Rows.Add(
                    b.BookingRef,
                    mainGuest,
                    roomNoStr,
                    $"{b.TotalAmount:N2} د.ل"
                );
            }

            if (dgvPayments.Rows.Count > 0)
            {
                dgvPayments.Rows[0].Selected = true;
                if (dgvPayments.Columns.Count > 0)
                    dgvPayments.CurrentCell = dgvPayments.Rows[0].Cells[0];
                PopulateSelectedBookingDetails();
            }
            else
            {
                ClearDetails();
            }
        }

        private void FilterControls_Changed(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvPayments_SelectionChanged(object sender, EventArgs e)
        {
            PopulateSelectedBookingDetails();
        }

        private void PopulateSelectedBookingDetails()
        {
            DataGridViewRow row = dgvPayments.SelectedRows.Count > 0
                ? dgvPayments.SelectedRows[0]
                : dgvPayments.CurrentRow;

            if (row == null)
            {
                ClearDetails();
                return;
            }

            string bRef = row.Cells["BookingRef"].Value?.ToString();
            _selectedBooking = _allBookings.FirstOrDefault(b => b.BookingRef == bRef);

            if (_selectedBooking != null)
            {
                txtBookingRef.Text = _selectedBooking.BookingRef;
                txtGuestName.Text = row.Cells["GuestName"].Value?.ToString();
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value?.ToString();
                txtTotalAmount.Text = $"{_selectedBooking.TotalAmount:N2} د.ل";
                txtCreatedAt.Text = _selectedBooking.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss");

                // Lookup employee name
                string empName = "غير حدد";
                if (!string.IsNullOrEmpty(_selectedBooking.CreatedByPassportNumber))
                {
                    try
                    {
                        DataTable dtEmp = DatabaseHelper.ExecuteQuery(
                            "SELECT FullName FROM Users WHERE PassportNumber = @pass",
                            new Dictionary<string, object> { { "@pass", _selectedBooking.CreatedByPassportNumber } }
                        );
                        if (dtEmp.Rows.Count > 0)
                        {
                            empName = dtEmp.Rows[0]["FullName"].ToString();
                        }
                        else
                        {
                            empName = _selectedBooking.CreatedByPassportNumber;
                        }
                    }
                    catch
                    {
                        empName = _selectedBooking.CreatedByPassportNumber;
                    }
                }
                txtCreatedBy.Text = empName;

                btnPrintFullInvoice.Enabled = true;
                btnPrintFullInvoice.BackColor = CTeal;
            }
            else
            {
                ClearDetails();
            }
        }

        private void ClearDetails()
        {
            _selectedBooking = null;
            if (dgvPayments != null) dgvPayments.ClearSelection();
            txtBookingRef.Clear();
            txtGuestName.Clear();
            txtRoomNumber.Clear();
            txtTotalAmount.Clear();
            txtCreatedAt.Clear();
            txtCreatedBy.Clear();
            btnPrintFullInvoice.Enabled = false;
            btnPrintFullInvoice.BackColor = Color.Gray;
        }

        private void btnPrintFullInvoice_Click(object sender, EventArgs e)
        {
            if (_selectedBooking == null) return;

            // Open the premium Crystal Report invoice viewer
            using (var viewer = new FrmInvoiceViewer(_selectedBooking.BookingRef))
            {
                viewer.ShowDialog();
            }
        }
    }
}
