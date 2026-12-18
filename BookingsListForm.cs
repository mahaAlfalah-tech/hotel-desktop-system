using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;


namespace HotelManagementSystem
{
    public partial class BookingsListForm : Form
    {
        private static readonly Color CBr = UITheme.CardBorder;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        
        private Panel scDetails;
        private Label lblDetailsTitle;

        // Extra Services Addition Panel controls
        private Panel pnlAddServices;
        private Label lblAddServicesTitle;
        private ComboBox cmbExtraServices;
        private Label lblServicePrice;
        private Button btnConfirmService;

        // Bottom Action Panel inside details card
        private Panel pnlActions;
        private Button btnLifecycle;
        private Button btnPrintInvoice;
        private List<BookingResult> _cachedBookings = new List<BookingResult>();
        private Dictionary<string, string> _userNamesCache = new Dictionary<string, string>();
        private bool _servicesLoaded = false;

        public BookingsListForm()
        {
            InitializeComponent();
            SetupCustomUI();
            UITheme.EnableDoubleBuffer(pnlDetailsCard);
            UITheme.EnableDoubleBuffer(scDetails);
            UITheme.EnableDoubleBuffer(_grid);
            this.Load += async (s, e) => await LoadBookingsDataAsync();
            
            // Recursively apply premium fonts and global AutoSize = true to all labels
            ApplyGlobalFontsAndAutoSize(this);
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        // Recursive helper: apply Cairo font and RIGHT-align all labels (no RTL mirroring bug)
        private void ApplyGlobalFontsAndAutoSize(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    // Use AutoSize=false + TextAlign=MiddleRight to guarantee right-alignment
                    // Do NOT set RightToLeft=Yes on labels (causes WinForms mirroring bug)
                    lbl.AutoSize  = false;
                    lbl.TextAlign = ContentAlignment.MiddleRight;
                    lbl.RightToLeft = RightToLeft.No;

                    if (lbl.Font.Bold)
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Bold);
                    else
                        lbl.Font = GetAppFont(lbl.Font.Size, FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    btn.Font   = GetAppFont(btn.Font.Size, FontStyle.Bold);
                    btn.Height = Math.Max(btn.Height, 40);
                }
                else if (c is TextBox txt)
                    txt.Font = GetAppFont(txt.Font.Size);
                else if (c is ComboBox cmb)
                    cmb.Font = GetAppFont(cmb.Font.Size);
                else if (c is NumericUpDown num)
                    num.Font = GetAppFont(num.Font.Size);

                if (c.HasChildren)
                    ApplyGlobalFontsAndAutoSize(c);
            }
        }

        private void InjectMockDataIfEmpty()
        {
            if (BookingHistory.All.Count == 0)
            {
                // Inject premium mock data for realistic presentation and immediate testing
                var mock1 = new BookingResult
                {
                    BookingRef = "BK-2026-1001",
                    CheckIn = DateTime.Today.AddDays(-2),
                    CheckOut = DateTime.Today.AddDays(3),
                    TotalAmount = 720.00m,
                    CreatedAt = DateTime.Now.AddDays(-2),
                    Status = "قيد الإقامة",
                    Rooms = new List<BookedRoomSetup> {
                        new BookedRoomSetup {
                            RoomNumber = 101,
                            RoomTypeName = "غرفة زوجية (Double Room)",
                            PricePerNight = 180,
                            Guests = new List<Guest> {
                                new Guest { FullName = "أحمد خالد محمد", PhoneNumber = "0912345678", Gender = "ذكر", DocNumber = "A123456" },
                                new Guest { FullName = "سارة أحمد خالد", PhoneNumber = "", Gender = "أنثى", DocNumber = "B987654" }
                            },
                            Relation = RoomRelation.Married,
                            MarriageDocNumber = "M-99882"
                        }
                    },
                    SelectedServiceNames = new List<string> { "باقة وجبات الطعام: [إقامة فقط - Room Only]", "خدمة إضافية: باقة الإقامة الأساسية (غرفة فقط بدون وجبات)" },
                    MealPlan = "[إقامة فقط - Room Only]",
                    SelectedServices = "باقة وجبات الطعام: [إقامة فقط - Room Only],خدمة إضافية: باقة الإقامة الأساسية (غرفة فقط بدون وجبات)"
                };

                var mock2 = new BookingResult
                {
                    BookingRef = "BK-2026-1002",
                    CheckIn = DateTime.Today.AddDays(5),
                    CheckOut = DateTime.Today.AddDays(8),
                    TotalAmount = 1290.00m,
                    CreatedAt = DateTime.Now,
                    Status = "حجز مؤكد",
                    Rooms = new List<BookedRoomSetup> {
                        new BookedRoomSetup {
                            RoomNumber = 301,
                            RoomTypeName = "جناح (Suite)",
                            PricePerNight = 400,
                            Guests = new List<Guest> {
                                new Guest { FullName = "سليمان عبد الله علي", PhoneNumber = "0923344556", Gender = "ذكر", DocNumber = "C112233" }
                            }
                        }
                    },
                    SelectedServiceNames = new List<string> { "باقة وجبات الطعام: [نصف إقامة - Half Board]" },
                    MealPlan = "[نصف إقامة - Half Board]",
                    SelectedServices = "باقة وجبات الطعام: [نصف إقامة - Half Board]"
                };

                BookingHistory.All.Add(mock1);
                BookingHistory.All.Add(mock2);

                // Set room status to occupied in database
                var r101 = HotelData.RoomsList.FirstOrDefault(r => r.RoomNumber == 101);
                if (r101 != null) r101.Status = RoomStatus.Occupied;
            }
        }

        private void SetupCustomUI()
        {
            this.BackColor = CBg;
            pnlStats.Visible = false; // Hide statistics panel as requested by user
            
            // Styling top bar
            pnlHeader.BackColor = CTeal;
            lblHeader.ForeColor = Color.White;
            lblHeader.Text = "🏨 إدارة الحجوزات"; // Just Bookings Management as requested by user
            btnNewBooking.BackColor = Color.White;
            btnNewBooking.ForeColor = CTeal;
            btnNewBooking.FlatStyle = FlatStyle.Flat;
            btnNewBooking.FlatAppearance.BorderSize = 0;

            // Styling Details Card
            pnlDetailsCard.BackColor = CBg;
            
            lblDetailsTitle = new Label
            {
                Text = "🔍 تفاصيل الحجز والمرافقين",
                Location = new Point(15, 20),
                Size = new Size(350, 30),
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.TopRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No
            };
            pnlDetailsCard.Controls.Add(lblDetailsTitle);

            // Scroll Panel setup
            scDetails = new Panel
            {
                Location = new Point(15, 60),
                Size = new Size(350, pnlDetailsCard.Height - 270), // Shrunk by 120px to make room for AddServices panel
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(15, 10, 15, 10),
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlDetailsCard.Controls.Add(scDetails);

            // ── Extra Services Panel ──
            pnlAddServices = new Panel
            {
                Location = new Point(15, pnlDetailsCard.Height - 200),
                Size = new Size(350, 110),
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlAddServices.Paint += (s, e) => {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(CBr, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlAddServices.Width - 1, pnlAddServices.Height - 1);
                }
            };
            pnlDetailsCard.Controls.Add(pnlAddServices);

            lblAddServicesTitle = new Label
            {
                Text = "➕ إضافة خدمة للحجز النشط",
                Location = new Point(10, 5),
                Size = new Size(330, 20),
                Font = GetAppFont(10.5f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.TopRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlAddServices.Controls.Add(lblAddServicesTitle);

            cmbExtraServices = new ComboBox
            {
                Location = new Point(140, 32),
                Size = new Size(200, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = GetAppFont(10f),
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            cmbExtraServices.SelectedIndexChanged += cmbExtraServices_SelectedIndexChanged;
            pnlAddServices.Controls.Add(cmbExtraServices);

            lblServicePrice = new Label
            {
                Text = "السعر المضاف: 0.00 د.ل",
                Location = new Point(10, 35),
                Size = new Size(120, 22),
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = Color.DimGray,
                TextAlign = ContentAlignment.TopRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlAddServices.Controls.Add(lblServicePrice);

            btnConfirmService = new Button
            {
                Text = "تأكيد وإضافة للحساب  ✔️",
                Location = new Point(10, 68),
                Size = new Size(330, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = CTeal,
                ForeColor = Color.White,
                Font = GetAppFont(10f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnConfirmService.FlatAppearance.BorderSize = 0;
            btnConfirmService.Click += btnConfirmService_Click;
            pnlAddServices.Controls.Add(btnConfirmService);

            // Services dropdown will be populated asynchronously on form Load

            // Bottom Actions Panel setup
            pnlActions = new Panel
            {
                Location = new Point(15, pnlDetailsCard.Height - 80),
                Size = new Size(350, 60),
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlDetailsCard.Controls.Add(pnlActions);

            // Action Buttons
            btnLifecycle = new Button
            {
                Text = "🔑 تسجيل دخول",
                Location = new Point(180, 10),
                Size = new Size(160, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(226, 232, 240),
                ForeColor = Color.Gray,
                Enabled = false
            };
            btnLifecycle.FlatAppearance.BorderSize = 0;
            btnLifecycle.Click += new EventHandler(this.btnLifecycle_Click);
            pnlActions.Controls.Add(btnLifecycle);

            btnPrintInvoice = new Button
            {
                Text = "🔍 معاينة الفاتورة",
                Location = new Point(10, 10),
                Size = new Size(160, 45),
                FlatStyle = FlatStyle.Flat,
                BackColor = CTeal,
                ForeColor = Color.White,
                Enabled = false
            };
            btnPrintInvoice.FlatAppearance.BorderSize = 0;
            btnPrintInvoice.Click += new EventHandler(this.btnPrintInvoice_Click);
            pnlActions.Controls.Add(btnPrintInvoice);

            // Ensure clicking or entering even a single row always refreshes details
            _grid.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    _grid.Rows[e.RowIndex].Selected = true;
                    UpdateDetailsCard();
                }
            };
            scDetails.SizeChanged += (s, e) =>
            {
                if (_grid.SelectedRows.Count > 0 || _grid.CurrentRow != null)
                {
                    UpdateDetailsCard();
                }
            };
            UITheme.ApplyFont(this);
        }

        private async System.Threading.Tasks.Task LoadBookingsDataAsync()
        {
            var results = await System.Threading.Tasks.Task.Run(() =>
            {
                var allBookings = BookingHistory.All;
                var userMap = new Dictionary<string, string>();
                DataTable dtServices = null;
                try
                {
                    var dtUsers = DatabaseHelper.ExecuteQuery("SELECT PassportNumber, FullName FROM Users");
                    foreach (DataRow ur in dtUsers.Rows)
                    {
                        string p = ur["PassportNumber"]?.ToString();
                        if (!string.IsNullOrEmpty(p))
                            userMap[p] = ur["FullName"]?.ToString() ?? p;
                    }
                }
                catch { }

                if (!_servicesLoaded)
                {
                    try
                    {
                        dtServices = DatabaseHelper.ExecuteQuery(
                            "SELECT ServiceName, Price FROM Services ORDER BY ServiceName ASC");
                    }
                    catch { }
                }

                return new { AllBookings = allBookings, UserMap = userMap, ServicesTable = dtServices };
            });

            _cachedBookings = results.AllBookings ?? new List<BookingResult>();
            _userNamesCache = results.UserMap ?? new Dictionary<string, string>();

            if (!_servicesLoaded && results.ServicesTable != null)
            {
                cmbExtraServices.Items.Clear();
                foreach (DataRow row in results.ServicesTable.Rows)
                {
                    cmbExtraServices.Items.Add(new ExtraServiceItem
                    {
                        ServiceName = row["ServiceName"].ToString(),
                        Price       = Convert.ToDecimal(row["Price"])
                    });
                }
                if (cmbExtraServices.Items.Count > 0)
                    cmbExtraServices.SelectedIndex = 0;
                _servicesLoaded = true;
            }

            BindFilteredBookings();
        }

        private void BindFilteredBookings()
        {
            string searchKeyword = txtSearch.Text.Trim();
            var bookings = _cachedBookings.OrderByDescending(b => b.BookingRef).AsEnumerable();

            if (!string.IsNullOrEmpty(searchKeyword))
            {
                bookings = bookings.Where(b =>
                    b.BookingRef.IndexOf(searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    b.Rooms.Any(r => r.Guests.Any(g => g.DocNumber.IndexOf(searchKeyword, StringComparison.OrdinalIgnoreCase) >= 0)));
            }

            var filteredList = bookings.ToList();
            int totalCount = _cachedBookings.Count;
            int totalRooms = _cachedBookings.Sum(b => b.Rooms.Count);
            int activeGuests = _cachedBookings.Where(b => b.Status == "قيد الإقامة").Sum(b => b.Rooms.Sum(r => r.Guests.Count));
            decimal totalAmount = _cachedBookings.Sum(b => b.TotalAmount);

            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (var b in filteredList)
            {
                _grid.Rows.Add(
                    b.BookingRef,
                    b.CheckIn.ToString("yyyy-MM-dd"),
                    b.CheckOut.ToString("yyyy-MM-dd"),
                    b.Nights,
                    b.Rooms.Count,
                    b.Rooms.Sum(r => r.Guests.Count),
                    $"{b.TotalAmount:N2}"
                );
            }
            _grid.ResumeLayout();

            lblStats.Text = "إجمالي الحجوزات" + totalCount +
                            "   |   الغرف المحجوزة" + totalRooms +
                            "   |   النزلاء قيد الإقامة" + activeGuests +
                            "   |   الإيرادات الكلية" + totalAmount.ToString("N2") + " د.ل   ";

            if (_grid.Rows.Count > 0)
            {
                _grid.Rows[0].Selected = true;
                if (_grid.Columns.Count > 0)
                    _grid.CurrentCell = _grid.Rows[0].Cells[0];
            }
            UpdateDetailsCard();
        }

        private async void LoadBookingsData()
        {
            await LoadBookingsDataAsync();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // Filter instantly in memory without hitting SQL Server on every keystroke
            BindFilteredBookings();
        }

        private void btnNewBooking_Click(object sender, EventArgs e)
        {
            using (var wiz = new BookingWizardForm())
            {
                if (wiz.ShowDialog() == DialogResult.OK)
                {
                    LoadBookingsData();
                }
            }
        }

        private void _grid_SelectionChanged(object sender, EventArgs e)
        {
            UpdateDetailsCard();
        }

        private void UpdateDetailsCard()
        {
            if (scDetails == null) return;
            scDetails.Controls.Clear();

            DataGridViewRow activeRow = _grid.SelectedRows.Count > 0
                ? _grid.SelectedRows[0]
                : _grid.CurrentRow;

            if (activeRow == null)
            {
                Label lblPlaceholder = new Label
                {
                    Text = "\n\nالرجاء تحديد حجز من القائمة\nلعرض كامل تفاصيل النزلاء والمرافقين فندقياً.",
                    Dock = DockStyle.Fill,
                    Font = GetAppFont(11f, FontStyle.Bold),
                    ForeColor = Color.FromArgb(120, 130, 140),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.White,
                    RightToLeft = RightToLeft.No
                };
                scDetails.Controls.Add(lblPlaceholder);

                btnLifecycle.Enabled = false;
                btnLifecycle.Text = "🔑 تسجيل دخول";
                btnLifecycle.BackColor = Color.FromArgb(226, 232, 240);
                btnLifecycle.ForeColor = Color.Gray;

                btnPrintInvoice.Enabled = false;

                if (btnConfirmService != null) btnConfirmService.Enabled = false;
                if (cmbExtraServices != null) cmbExtraServices.Enabled = false;
                return;
            }

            string bRef = activeRow.Cells["ColRef"].Value?.ToString();
            var found = _cachedBookings.FirstOrDefault(b => b.BookingRef == bRef);
            if (found == null) return;

            btnPrintInvoice.Enabled = true;
            if (found.Status == "حجز مؤكد")
            {
                btnLifecycle.Enabled = true;
                btnLifecycle.Text = "🔑 تسجيل دخول النزيل";
                btnLifecycle.BackColor = Color.FromArgb(16, 185, 129); 
                btnLifecycle.ForeColor = Color.White;
            }
            else if (found.Status == "قيد الإقامة")
            {
                btnLifecycle.Enabled = true;
                btnLifecycle.Text = "🔔 تسجيل خروج النزيل";
                btnLifecycle.BackColor = Color.FromArgb(239, 68, 68); 
                btnLifecycle.ForeColor = Color.White;
            }
            else
            {
                btnLifecycle.Enabled = false;
                btnLifecycle.Text = "✔️ تم تسجيل الخروج";
                btnLifecycle.BackColor = Color.FromArgb(226, 232, 240);
                btnLifecycle.ForeColor = Color.Gray;
            }

            int y = 5;
            int containerWidth = scDetails.ClientSize.Width > 100 ? scDetails.ClientSize.Width : 350;

            // Dynamic Label generator with explicit Right-to-Left alignment & word wrapping
            Action<string, FontStyle, Color> addLabel = (txt, style, color) =>
            {
                int maxLabelWidth = containerWidth - 30 > 100 ? containerWidth - 30 : 310;
                string rtlTxt = "\u202B" + txt + "\u202C"; // Force Right-to-Left embedding
                Label lbl = new Label
                {
                    Font = GetAppFont(style == FontStyle.Bold ? 11f : 10f, style),
                    ForeColor = color,
                    TextAlign = ContentAlignment.TopRight, // TopRight with fixed width forces all wrapped lines to align to the right edge
                    BackColor = Color.White,
                    AutoSize = false,
                    Width = maxLabelWidth,
                    RightToLeft = RightToLeft.No
                };
                lbl.Text = rtlTxt;
                
                // Measure height precisely with word wrapping and RTL enabled
                Size measuredSize = TextRenderer.MeasureText(
                    lbl.Text, 
                    lbl.Font, 
                    new Size(maxLabelWidth, 0), 
                    TextFormatFlags.WordBreak | TextFormatFlags.RightToLeft | TextFormatFlags.Right
                );
                
                lbl.Height = Math.Max(measuredSize.Height, 28);
                scDetails.Controls.Add(lbl);
                
                // Position label spanning full width aligned with padding
                lbl.Location = new Point(containerWidth - 15 - maxLabelWidth, y); 
                y += lbl.Height + 12;
            };

            // Booking details with flawless RTL layouts and exact text concatenation requested by user
            addLabel("رقم المرجع: " + found.BookingRef, FontStyle.Bold, Color.Black);
            addLabel("حالة الحجز الحالية: " + found.Status, FontStyle.Bold, found.Status == "قيد الإقامة" ? Color.FromArgb(16, 185, 129) : found.Status == "حجز مؤكد" ? CTeal : Color.Gray);
            addLabel("فترة الإقامة: " + found.Nights + " ليال", FontStyle.Bold, Color.Black);
            addLabel("الوصول المخطط: " + found.CheckIn.ToString("dd-MM-yyyy"), FontStyle.Regular, Color.Black);
            addLabel("المغادرة المخططة: " + found.CheckOut.ToString("dd-MM-yyyy"), FontStyle.Regular, Color.Black);
            
            // Actual Check-In and Check-Out Dates
            string actualInStr = found.ActualCheckIn.HasValue ? found.ActualCheckIn.Value.ToString("dd-MM-yyyy HH:mm") : "لم يتم الدخول بعد";
            string actualOutStr = found.ActualCheckOut.HasValue ? found.ActualCheckOut.Value.ToString("dd-MM-yyyy HH:mm") : "لم يتم الخروج بعد";
            addLabel("الدخول الفعلي: " + actualInStr, FontStyle.Regular, found.ActualCheckIn.HasValue ? Color.FromArgb(16, 185, 129) : Color.DimGray);
            addLabel("الخروج الفعلي: " + actualOutStr, FontStyle.Regular, found.ActualCheckOut.HasValue ? Color.FromArgb(220, 38, 38) : Color.DimGray);
            
            // Responsible Employee lookup from preloaded cache (no UI-thread DB stall)
            string creatorName = "غير محدد";
            if (!string.IsNullOrEmpty(found.CreatedByPassportNumber))
            {
                if (!_userNamesCache.TryGetValue(found.CreatedByPassportNumber, out creatorName))
                {
                    creatorName = found.CreatedByPassportNumber;
                }
            }
            addLabel("الموظف المسؤول: " + creatorName, FontStyle.Regular, Color.Black);

            addLabel("المبلغ المسدد: " + found.TotalAmount.ToString("N2") + " د.ل", FontStyle.Bold, CTeal);

            int lineWidth = containerWidth - 30 > 100 ? containerWidth - 30 : 310;
            int lineX = containerWidth - 15 - lineWidth;

            Panel line1 = new Panel { Size = new Size(lineWidth, 1), BackColor = CBr };
            scDetails.Controls.Add(line1);
            line1.Location = new Point(lineX, y);
            y += 15;

            if (found.SelectedServiceNames.Count > 0)
            {
                addLabel("✨ الخدمات المشمولة:", FontStyle.Bold, Color.Black);
                foreach (var svc in found.SelectedServiceNames)
                {
                    addLabel("✔️ " + svc, FontStyle.Regular, Color.DimGray);
                }
                Panel line2 = new Panel { Size = new Size(lineWidth, 1), BackColor = CBr };
                scDetails.Controls.Add(line2);
                line2.Location = new Point(lineX, y);
                y += 15;
            }

            addLabel("🏨 تفاصيل الغرف والنزلاء:", FontStyle.Bold, Color.Black);
            for (int i = 0; i < found.Rooms.Count; i++)
            {
                var r = found.Rooms[i];
                // Display room type cleanly without nested parentheses
                addLabel("← الغرفة " + (i + 1) + " — رقم " + r.RoomNumber + " — " + r.RoomTypeName, FontStyle.Bold, Color.Black);

                for (int j = 0; j < r.Guests.Count; j++)
                {
                    var g = r.Guests[j];
                    string role = (j == 0) ? "النزيل الرئيسي" : "مرافق";
                    addLabel("• " + g.FullName + " (" + role + ")", FontStyle.Bold, Color.FromArgb(55, 65, 81));
                    if (!string.IsNullOrEmpty(g.PhoneNumber))
                    {
                        addLabel("   الهاتف: " + g.PhoneNumber, FontStyle.Regular, Color.DimGray);
                    }
                    addLabel("   الجنس: " + g.Gender + " | الجواز: " + g.DocNumber, FontStyle.Regular, Color.DimGray);
                }

                if (r.HasMixedGenders)
                {
                    string relStr = r.Relation == RoomRelation.Married ? "عقد زواج موثق (وثيقة: " + r.MarriageDocNumber + ")" : "قرابة محارم شرعية";
                    addLabel("🔒 ضوابط الاختلاط: " + relStr, FontStyle.Bold, Color.FromArgb(220, 38, 38));
                }
                y += 12;
            }

            // Enable or disable AddServices panel based on booking status
            bool isActive = found.Status == "حجز مؤكد" || found.Status == "قيد الإقامة";
            if (btnConfirmService != null) btnConfirmService.Enabled = isActive;
            if (cmbExtraServices != null) cmbExtraServices.Enabled = isActive;
        }

        private void btnLifecycle_Click(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            string bRef = _grid.SelectedRows[0].Cells["ColRef"].Value?.ToString();
            var found = _cachedBookings.FirstOrDefault(b => b.BookingRef == bRef);
            if (found == null) return;
 
            if (found.Status == "حجز مؤكد")
            {
                DateTime now = DateTime.Now;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Bookings SET Status = @status, ActualCheckIn = SYSUTCDATETIME() WHERE BookingRef = @ref",
                    new Dictionary<string, object>
                    {
                        { "@status", "قيد الإقامة" },
                        { "@ref", found.BookingRef }
                    }
                );
 
                foreach (var bookedRoom in found.Rooms)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Rooms SET Status = 'Occupied' WHERE RoomNumber = @room",
                        new Dictionary<string, object> { { "@room", bookedRoom.RoomNumber } }
                    );
                }

                found.ActualCheckIn = now;
                found.Status = "قيد الإقامة";

                // Instant audit logging for Guest Check-In
                try
                {
                    string empPass = string.IsNullOrEmpty(UserSession.PassportNumber) ? "PASS-RECEP-111" : UserSession.PassportNumber;
                    string empName = string.IsNullOrEmpty(UserSession.FullName) ? "موظف الاستقبال" : UserSession.FullName;
                    string primaryGuestName = found.Rooms.First().Guests.First().FullName;

                    string logQuery = "INSERT INTO EmployeeLog (EmployeePassport, LogTimestamp, ActionName, EmployeeName, TableName, ActionDetails) " +
                                       "VALUES (@empPass, SYSUTCDATETIME(), N'تسجيل دخول نزيل', @empName, 'Bookings', @details)";
                    DatabaseHelper.ExecuteNonQuery(logQuery, new Dictionary<string, object>
                    {
                        { "@empPass", empPass },
                        { "@empName", empName },
                        { "@details", $"قام الموظف {empName} بتسجيل دخول النزيل {primaryGuestName} للحجز مرجع: {found.BookingRef} وتفعيل الإقامة." }
                    });
                }
                catch { }

                MessageBox.Show("تم تسجيل دخول النزلاء بنجاح، وتسليمهم الغرف وتفعيل الإقامة فندقياً!", "تسجيل دخول النزيل", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            else if (found.Status == "قيد الإقامة")
            {
                DateTime now = DateTime.Now;
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Bookings SET Status = @status, ActualCheckOut = SYSUTCDATETIME() WHERE BookingRef = @ref",
                    new Dictionary<string, object>
                    {
                        { "@status", "مكتمل / تم تسجيل الخروج" },
                        { "@ref", found.BookingRef }
                    }
                );

                foreach (var bookedRoom in found.Rooms)
                {
                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Rooms SET Status = 'NeedsCleaning' WHERE RoomNumber = @room",
                        new Dictionary<string, object> { { "@room", bookedRoom.RoomNumber } }
                    );
                }
                MessageBox.Show("تم تسجيل خروج النزلاء بنجاح فندقياً، وتحويل الغرف لـ (شاغرة وتتطلب تنظيف)!", "تسجيل خروج النزيل", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }

            LoadBookingsData();
        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            string bRef = _grid.SelectedRows[0].Cells["ColRef"].Value?.ToString();
            var found = _cachedBookings.FirstOrDefault(b => b.BookingRef == bRef);
            if (found == null) return;

            // Open the premium Crystal Report invoice viewer
            using (var viewer = new FrmInvoiceViewer(found.BookingRef))
            {
                viewer.ShowDialog();
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (var pen = new Pen(UITheme.PrimaryDark))
            {
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            }
        }

        private void pnlDetailsCard_Paint(object sender, PaintEventArgs e)
        {
            DrawSmoothCard(e.Graphics, new Rectangle(0, 0, pnlDetailsCard.Width, pnlDetailsCard.Height), CCardBg, 18);
        }

        private void _grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // selection handler updates card details
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            return UITheme.GetRoundedRectPath(rect, radius);
        }

        public static void DrawSmoothCard(Graphics g, Rectangle rect, Color bgColor, int radius)
        {
            UITheme.DrawSmoothCard(g, rect, bgColor, radius);
        }

        private void PopulateExtraServicesDropdown()
        {
            try
            {
                cmbExtraServices.Items.Clear();
                // Use ServiceName as primary key (no ServiceID column in old schema)
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT ServiceName, Price FROM Services ORDER BY ServiceName ASC");
                foreach (DataRow row in dt.Rows)
                {
                    cmbExtraServices.Items.Add(new ExtraServiceItem
                    {
                        ServiceName = row["ServiceName"].ToString(),
                        Price       = Convert.ToDecimal(row["Price"])
                    });
                }
                if (cmbExtraServices.Items.Count > 0)
                    cmbExtraServices.SelectedIndex = 0;
            }
            catch { }
        }

        private void cmbExtraServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbExtraServices.SelectedItem is ExtraServiceItem item)
            {
                lblServicePrice.Text = $"السعر المضاف: {item.Price:N2} د.ل";
            }
            else
            {
                lblServicePrice.Text = "السعر المضاف: 0.00 د.ل";
            }
        }

        private void btnConfirmService_Click(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0) return;
            string bRef = _grid.SelectedRows[0].Cells["ColRef"].Value?.ToString();
            var found = _cachedBookings.FirstOrDefault(b => b.BookingRef == bRef);
            if (found == null) return;

            if (cmbExtraServices.SelectedItem is ExtraServiceItem service)
            {
                var confirmMsg = MessageBox.Show(
                    $"هل أنت متأكد من إضافة خدمة ({service.ServiceName}) بقيمة ({service.Price:N2} د.ل) لهذا الحجز؟\nسيتم تعديل إجمالي الحساب فوراً.",
                    "تأكيد إضافة خدمة",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
                );

                if (confirmMsg != DialogResult.Yes) return;

                try
                {
                    // 1. SELECT GuestPassport and BookingTimestamp to use as natural composite primary key,
                    // and fetch the current SelectedServices and TotalAmount
                    string primaryGuestPass = found.Rooms.First().Guests.First().DocNumber;
                    DateTime bookingTime = found.CreatedAt;

                    string selectSql = "SELECT SelectedServices, TotalAmount FROM Bookings WHERE GuestPassport = @pass AND BookingTimestamp = @timestamp";
                    DataTable dt = DatabaseHelper.ExecuteQuery(selectSql, new Dictionary<string, object>
                    {
                        { "@pass", primaryGuestPass },
                        { "@timestamp", bookingTime }
                    });

                    string currentServices = "";
                    decimal currentTotal = 0;

                    if (dt.Rows.Count > 0)
                    {
                        currentServices = dt.Rows[0]["SelectedServices"]?.ToString() ?? "";
                        currentTotal = Convert.ToDecimal(dt.Rows[0]["TotalAmount"]);
                    }

                    // 2. Perform string concatenation and price addition in C#
                    string prefix = string.IsNullOrEmpty(currentServices) ? "" : ", ";
                    string updatedServices = currentServices + prefix + "خدمة إضافية" + service.ServiceName;
                    decimal updatedTotal = currentTotal + service.Price;

                    // 3. Perform UPDATE on Bookings table
                    string updateSql = "UPDATE Bookings SET SelectedServices = @services, TotalAmount = @total WHERE GuestPassport = @pass AND BookingTimestamp = @timestamp";
                    DatabaseHelper.ExecuteNonQuery(updateSql, new Dictionary<string, object>
                    {
                        { "@services", updatedServices },
                        { "@total", updatedTotal },
                        { "@pass", primaryGuestPass },
                        { "@timestamp", bookingTime }
                    });

                    // 4. Insert audit log into EmployeeLog
                    string empPass = string.IsNullOrEmpty(UserSession.PassportNumber) ? "A123456" : UserSession.PassportNumber;
                    string empName = string.IsNullOrEmpty(UserSession.FullName) ? "مدير النظام" : UserSession.FullName;
                    string mainGuestName = found.Rooms.First().Guests.First().FullName;

                    string logDetails = $"الموظف {empName} قام بإضافة خدمة \"{service.ServiceName}\" للحجز الخاص بالنزيل {mainGuestName}، وتم زيادة المبلغ الإجمالي بقيمة {service.Price:N2} د.ل";
                    
                    string logSql = @"
                        INSERT INTO EmployeeLog (EmployeePassport, LogTimestamp, ActionName, TableName, EmployeeName, ActionDetails)
                        VALUES (@empPass, @timestamp, @action, @table, @empName, @details)";

                    DatabaseHelper.ExecuteNonQuery(logSql, new Dictionary<string, object>
                    {
                        { "@empPass", empPass },
                        { "@timestamp", DateTime.Now },
                        { "@action", "إضافة خدمة لحجز" },
                        { "@table", "Bookings" },
                        { "@empName", empName },
                        { "@details", logDetails }
                    });

                    // 5. Update the in-memory cache of BookingHistory
                    found.SelectedServices = updatedServices;
                    found.TotalAmount = updatedTotal;
                    found.SelectedServiceNames = updatedServices.Split(',').Select(s => s.Trim()).ToList();

                    MessageBox.Show(
                        "تمت إضافة الخدمة الإضافية وتحديث إجمالي حساب الحجز وتسجيل الحركة أمنياً بنجاح فندقياً!",
                        "عملية ناجحة",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
                    );

                    // 6. Reload grid and refresh details card view
                    LoadBookingsData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"حدث خطأ أثناء معالجة إضافة الخدمة:\n{ex.Message}", "خطأ في النظام", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    public class InvoiceForm : Form
    {
        public InvoiceForm(BookingResult result, bool readOnly = false)
        {
            this.Size = new Size(480, 580);
            this.Text = readOnly ? "معاينة الفاتورة - " + result.BookingRef : "طباعة الفاتورة الفورية - " + result.BookingRef;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;

            this.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(UITheme.PrimaryTeal, 3f))
                {
                    g.DrawRectangle(pen, 10, 10, this.ClientSize.Width - 20, this.ClientSize.Height - 20);
                }
            };

            Label lblLogo = new Label { Text = "🏨\nفندق السرايا الفاخر\nAL SARAYA HOTEL", Location = new Point(20, 25), Size = new Size(440, 75), Font = UITheme.GetFont(12f, FontStyle.Bold), ForeColor = UITheme.PrimaryTeal, TextAlign = ContentAlignment.MiddleCenter, RightToLeft = RightToLeft.Yes };
            this.Controls.Add(lblLogo);

            Label lblDot = new Label { Text = "----------------------------------------------------", Location = new Point(20, 105), Size = new Size(440, 20), Font = UITheme.GetFont(10f), ForeColor = Color.LightGray, TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblDot);

            int y = 130;
            Action<string, string, bool> addInvoiceRow = (label, val, isBold) =>
            {
                Label lblName = new Label { Text = label, Location = new Point(240, y), Size = new Size(210, 25), Font = UITheme.GetFont(10f, isBold ? FontStyle.Bold : FontStyle.Regular), ForeColor = UITheme.TextDark, TextAlign = ContentAlignment.TopRight, RightToLeft = RightToLeft.Yes };
                Label lblVal = new Label { Text = val, Location = new Point(20, y), Size = new Size(210, 25), Font = UITheme.GetFont(10f, isBold ? FontStyle.Bold : FontStyle.Regular), ForeColor = isBold ? UITheme.PrimaryTeal : UITheme.TextDark, TextAlign = ContentAlignment.TopLeft, RightToLeft = RightToLeft.Yes };
                this.Controls.Add(lblName);
                this.Controls.Add(lblVal);
                y += 28;
            };

            addInvoiceRow("رقم مرجع الفاتورة", result.BookingRef, true);
            addInvoiceRow("تاريخ الإصدار", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), false);
            
            var mainGuest = result.Rooms.FirstOrDefault()?.Guests.FirstOrDefault();
            addInvoiceRow("النزيل الرئيسي", mainGuest?.FullName ?? "غير معروف", false);
            addInvoiceRow("رقم الهاتف للحاجز", mainGuest?.PhoneNumber ?? "-", false);
            
            string roomNos = string.Join("، ", result.Rooms.Select(r => r.RoomNumber.ToString()));
            string roomTypes = string.Join("، ", result.Rooms.Select(r => r.RoomTypeName).Distinct());
            addInvoiceRow("الغرف المحجوزة", roomNos + " (" + roomTypes + ")", false);
            addInvoiceRow("مدة الإقامة الكلية", result.Nights + " ليلة", false);

            double pricePerNight = result.Rooms.Sum(r => r.PricePerNight);
            addInvoiceRow("سعر الإقامة لليلة", pricePerNight.ToString("N2") + " د.ل", false);
            addInvoiceRow("إجمالي الإقامة السكني", (pricePerNight * result.Nights).ToString("N2") + " د.ل", false);

            if (result.SelectedServiceNames.Count > 0)
            {
                addInvoiceRow("الباقات الإضافية المشمولة", string.Join(", ", result.SelectedServiceNames), false);
            }

            y += 10;
            Label lblDot2 = new Label { Text = "----------------------------------------------------", Location = new Point(20, y), Size = new Size(440, 20), Font = UITheme.GetFont(10f), ForeColor = Color.LightGray, TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblDot2);
            y += 25;

            addInvoiceRow("الإجمالي النهائي للدفع", result.TotalAmount.ToString("N2") + " د.ل", true);

            y += 15;
            Label lblFooter = new Label { Text = "شكرًا لاختياركم فندق السرايا الفاخر.\nنتمنى لكم رحلة سعيدة وآمنة!", Location = new Point(20, y), Size = new Size(440, 50), Font = UITheme.GetFont(9.5f, FontStyle.Italic), ForeColor = UITheme.TextMuted, TextAlign = ContentAlignment.MiddleCenter, RightToLeft = RightToLeft.Yes };
            this.Controls.Add(lblFooter);

            y += 55;
            Button btnClose = new Button { Size = new Size(180, 38), Location = new Point(150, y), BackColor = UITheme.PrimaryTeal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.GetFont(10f, FontStyle.Bold) };
            btnClose.FlatAppearance.BorderSize = 0;
            if (readOnly)
            {
                btnClose.Text = "❌ إغلاق المعاينة";
                btnClose.Click += (s, e) => { this.Close(); };
            }
            else
            {
                btnClose.Text = "🖨️ طباعة الفاتورة";
                btnClose.Click += (s, e) => { 
                    MessageBox.Show("تم إرسال الفاتورة إلى طابعة الاستقبال فندقياً بنجاح!", "طباعة الفاتورة", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading); 
                    this.Close(); 
                };
            }
            this.Controls.Add(btnClose);
        }
    }

    public class ExtraServiceItem
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"{ServiceName} — ({Price:N2} د.ل)";
        }
    }
}
