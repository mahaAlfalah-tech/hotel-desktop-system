using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class GuestsManagementForm : Form
    {
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CTealHover = UITheme.PrimaryDark;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CBr = UITheme.CardBorder;
        private static readonly Color CTextDark = UITheme.TextDark;

        public GuestsManagementForm()
        {
            InitializeComponent();
            BuildRuntimeUI();
            UITheme.ApplyFont(this);
            this.Load += async (s, e) => await LoadGuestsDataAsync();
            dgvGuests.CellClick += dgvGuests_SelectionChanged;
        }

        private void BuildRuntimeUI()
        {
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryDark))
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };
            pnlSidebar.Paint += (s, e) =>
            {
                using (var pen = new Pen(CBr))
                    e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
            };
            pnlFilter.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, pnlFilter.Width, pnlFilter.Height), Color.White, 12);
            };

            lblFilter = new Label
            {
                Text = "تصنيف النزلاء",
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = CTeal,
                Size = new Size(90, 25),
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlFilter.Controls.Add(lblFilter);

            cmbFilterType = new ComboBox
            {
                Size = new Size(160, 32),
                Font = GetAppFont(10f),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbFilterType.Items.AddRange(new string[] { "عرض الكل", "الحُجّاز الماليين فقط", "المرافقين فقط" });
            cmbFilterType.SelectedIndex = 0;
            cmbFilterType.SelectedIndexChanged += cmbFilterType_SelectedIndexChanged;
            pnlFilter.Controls.Add(cmbFilterType);

            lblSearch = new Label
            {
                Text = "🔍 بحث (رقم الحجز / رقم الجواز)",
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = CTeal,
                Size = new Size(230, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlFilter.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Size = new Size(160, 32),
                Font = GetAppFont(10f),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += txtSearch_TextChanged;
            pnlFilter.Controls.Add(txtSearch);

            Action layoutFilters = () =>
            {
                int w = pnlFilter.Width;
                lblFilter.Location = new Point(Math.Max(8, w - 105), 15);
                cmbFilterType.Location = new Point(Math.Max(8, w - 275), 11);
                lblSearch.Location = new Point(Math.Max(8, w - 515), 15);
                txtSearch.Location = new Point(Math.Max(8, w - 685), 11);
            };
            pnlFilter.Resize += (s, e) => layoutFilters();
            layoutFilters();

            Panel pnlSpacer = new Panel { Dock = DockStyle.Top, Height = 12 };
            pnlMainContent.Controls.Add(pnlSpacer);
            pnlFilter.SendToBack();
            pnlSpacer.BringToFront();
            dgvGuests.BringToFront();

            UITheme.StyleDataGridView(dgvGuests, UITheme.TableHeaderBlue);

            int y = 15;
            int ctrWidth = 250;
            int ctrX = 10;

            lblSidebarTitle = new Label
            {
                Text = "🔍 الملف الشخصي التفاعلي للنزيل",
                Location = new Point(ctrX, y),
                Size = new Size(ctrWidth, 30),
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblSidebarTitle);
            y += 38;

            Action<string, TextBox> addInputRow = (label, txtBox) =>
            {
                Label lbl = new Label
                {
                    Text = label,
                    Location = new Point(ctrX, y),
                    Size = new Size(ctrWidth, 22),
                    Font = GetAppFont(9.5f, FontStyle.Bold),
                    ForeColor = Color.DimGray,
                    TextAlign = ContentAlignment.TopLeft,
                    RightToLeft = RightToLeft.Yes
                };
                pnlSidebar.Controls.Add(lbl);
                y += 24;

                txtBox.Location = new Point(ctrX, y);
                txtBox.Size = new Size(ctrWidth, 32);
                txtBox.Font = GetAppFont(10.5f);
                txtBox.ReadOnly = true;
                txtBox.BackColor = UITheme.SoftTintBg;
                txtBox.BorderStyle = BorderStyle.FixedSingle;
                txtBox.RightToLeft = RightToLeft.Yes;
                txtBox.TextAlign = HorizontalAlignment.Right;
                pnlSidebar.Controls.Add(txtBox);
                y += 38;
            };

            txtFullName = new TextBox();
            addInputRow("الاسم الكامل للنزيل", txtFullName);

            txtPassport = new TextBox { CharacterCasing = CharacterCasing.Upper };
            addInputRow("رقم جواز السفر / إثبات الهوية", txtPassport);

            txtPhone = new TextBox();
            addInputRow("رقم الهاتف للتواصل", txtPhone);

            txtGender = new TextBox();
            addInputRow("الجنس", txtGender);

            txtBookingRef = new TextBox();
            addInputRow("رقم مرجع الحجز", txtBookingRef);

            txtRoomNumber = new TextBox();
            addInputRow("رقم الغرفة", txtRoomNumber);

            txtCurrentStatus = new TextBox();
            addInputRow("حالة الإقامة الحالية", txtCurrentStatus);

            pnlCompanionAlert = new Panel
            {
                Location = new Point(ctrX, y),
                Size = new Size(ctrWidth, 115),
                BackColor = UITheme.PastelPeach,
                Visible = false,
                Padding = new Padding(10)
            };
            pnlCompanionAlert.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(UITheme.Warning, 1.5f))
                {
                    var rect = new Rectangle(0, 0, pnlCompanionAlert.Width - 1, pnlCompanionAlert.Height - 1);
                    e.Graphics.DrawRectangle(pen, rect);
                }
            };

            lblCompanionAlertText = new Label
            {
                Text = "هذا النزيل مسجل كمرافق في الحجز التابع للنزيل الرئيسي: -",
                Location = new Point(10, 10),
                Size = new Size(ctrWidth - 20, 95),
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 83, 9),
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes,
                BackColor = Color.Transparent
            };
            pnlCompanionAlert.Controls.Add(lblCompanionAlertText);
            pnlSidebar.Controls.Add(pnlCompanionAlert);

            int yLoyaltyStart = y;

            lblLoyaltyTitle = new Label
            {
                Text = "💎 سجل الإقامة والولاء بالفندق",
                Location = new Point(ctrX, yLoyaltyStart),
                Size = new Size(ctrWidth, 30),
                Font = GetAppFont(11f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblLoyaltyTitle);
            yLoyaltyStart += 32;

            lblVisitsCount = new Label
            {
                Text = "عدد الزيارات السابقة:  -",
                Location = new Point(ctrX, yLoyaltyStart),
                Size = new Size(ctrWidth, 26),
                Font = GetAppFont(10.5f, FontStyle.Regular),
                ForeColor = CTextDark,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblVisitsCount);
            yLoyaltyStart += 28;

            lblTotalPaid = new Label
            {
                Text = "إجمالي المبالغ المدفوعة:  -",
                Location = new Point(ctrX, yLoyaltyStart),
                Size = new Size(ctrWidth, 26),
                Font = GetAppFont(10.5f, FontStyle.Regular),
                ForeColor = CTextDark,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblTotalPaid);
            yLoyaltyStart += 35;

            Panel divLoyalty = new Panel { Name = "divLoyalty", Size = new Size(ctrWidth, 1), BackColor = CBr, Location = new Point(ctrX, yLoyaltyStart) };
            pnlSidebar.Controls.Add(divLoyalty);
            yLoyaltyStart += 15;

            lblCompanionsTitle = new Label
            {
                Text = "👥 المرافقون في الحجوزات السابقة",
                Location = new Point(ctrX, yLoyaltyStart),
                Size = new Size(ctrWidth, 30),
                Font = GetAppFont(11f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.TopLeft,
                RightToLeft = RightToLeft.Yes
            };
            pnlSidebar.Controls.Add(lblCompanionsTitle);
            yLoyaltyStart += 30;

            dgvCompanions = new DataGridView
            {
                Location = new Point(ctrX, yLoyaltyStart),
                Size = new Size(ctrWidth, 120),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                GridColor = CBr,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowTemplate = { Height = 34 }
            };
            dgvCompanions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCompanions.ColumnHeadersHeight = 36;
            dgvCompanions.EnableHeadersVisualStyles = false;
            dgvCompanions.ColumnHeadersDefaultCellStyle.BackColor = UITheme.SoftTintBg;
            dgvCompanions.ColumnHeadersDefaultCellStyle.ForeColor = CTextDark;
            dgvCompanions.ColumnHeadersDefaultCellStyle.Font = GetAppFont(9f, FontStyle.Bold);
            dgvCompanions.DefaultCellStyle.Font = GetAppFont(9f);
            pnlSidebar.Controls.Add(dgvCompanions);
            yLoyaltyStart += 135;

            y = Math.Max(yLoyaltyStart, y + 125);

            Panel divButtons = new Panel { Size = new Size(ctrWidth, 1), BackColor = CBr, Location = new Point(ctrX, y) };
            pnlSidebar.Controls.Add(divButtons);
            y += 20;

            btnBookGuest = new Button
            {
                Text = "حجز جديد لهذا النزيل  📅",
                Location = new Point(ctrX, y),
                Size = new Size(ctrWidth, 50),
                FlatStyle = FlatStyle.Flat,
                BackColor = CTeal,
                ForeColor = Color.White,
                Font = GetAppFont(10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            btnBookGuest.FlatAppearance.BorderSize = 0;
            btnBookGuest.Click += btnBookGuest_Click;
            pnlSidebar.Controls.Add(btnBookGuest);
            y += 70;

            pnlSidebar.AutoScrollMinSize = new Size(0, y);
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private async Task LoadGuestsDataAsync()
        {
            try
            {
                // Unified dynamic SQL UNION query combining primary bookers and room companions in one clean grid with current check-in status
                string unionQuery = @"
                    SELECT 
                        PassportNumber AS [PassportNumber], 
                        FullName AS [FullName], 
                        Gender AS [Gender], 
                        Phone AS [Phone],
                        N'حاجز رئيسي' AS [GuestType],
                        ISNULL((
                            SELECT TOP 1 N'مقيم (غرفة ' + CAST(BG.RoomNumber AS NVARCHAR(10)) + N')'
                            FROM BookingGuests BG
                            JOIN Bookings B ON BG.BookingRef = B.BookingRef
                            WHERE BG.GuestPassportNumber = PassportNumber AND B.Status = N'قيد الإقامة'
                        ), N'غير مقيم') AS [CurrentStatus],
                        ISNULL((
                            SELECT STUFF((
                                SELECT ',' + BG.BookingRef
                                FROM BookingGuests BG
                                WHERE BG.GuestPassportNumber = PassportNumber
                                FOR XML PATH('')
                            ), 1, 1, '')
                        ), '') AS [BookingRefs]
                    FROM Guests
                    UNION ALL
                    SELECT 
                        CompanionPassport AS [PassportNumber], 
                        FullName AS [FullName], 
                        Gender AS [Gender], 
                        N'مرافق (N/A)' AS [Phone],
                        N'مرافق' AS [GuestType],
                        ISNULL((
                            SELECT TOP 1 N'مقيم (غرفة ' + CAST(BG.RoomNumber AS NVARCHAR(10)) + N')'
                            FROM BookingGuests BG
                            JOIN Bookings B ON BG.BookingRef = B.BookingRef
                            WHERE BG.GuestPassportNumber = CompanionPassport AND B.Status = N'قيد الإقامة'
                        ), N'غير مقيم') AS [CurrentStatus],
                        ISNULL((
                            SELECT STUFF((
                                SELECT ',' + BG.BookingRef
                                FROM BookingGuests BG
                                WHERE BG.GuestPassportNumber = CompanionPassport
                                FOR XML PATH('')
                            ), 1, 1, '')
                        ), '') AS [BookingRefs]
                    FROM Companions
                    ORDER BY FullName ASC";

                DataTable dt = await Task.Run(() => DatabaseHelper.ExecuteQuery(unionQuery));
                dgvGuests.DataSource = dt;

                // Adjust column headers
                if (dgvGuests.Columns.Contains("PassportNumber")) dgvGuests.Columns["PassportNumber"].HeaderText = "رقم جواز السفر";
                if (dgvGuests.Columns.Contains("FullName")) dgvGuests.Columns["FullName"].HeaderText = "الاسم الكامل للنزيل";
                if (dgvGuests.Columns.Contains("Gender")) dgvGuests.Columns["Gender"].HeaderText = "الجنس";
                if (dgvGuests.Columns.Contains("GuestType")) dgvGuests.Columns["GuestType"].HeaderText = "نوع النزيل (التصنيف)";
                if (dgvGuests.Columns.Contains("CurrentStatus")) dgvGuests.Columns["CurrentStatus"].HeaderText = "حالة الإقامة الحالية";
                
                // Hide detailed columns in grid
                if (dgvGuests.Columns.Contains("Phone")) dgvGuests.Columns["Phone"].Visible = false;
                if (dgvGuests.Columns.Contains("BookingRefs")) dgvGuests.Columns["BookingRefs"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء تحميل الدليل الموحد للنزلاء والمرافقين:\n" + ex.Message, "خطأ قاعدة بيانات", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        private void ApplyFilters()
        {
            if (dgvGuests.DataSource is DataTable dt)
            {
                try { dt.Locale = new System.Globalization.CultureInfo("ar"); } catch { }

                List<string> filters = new List<string>();

                // 1. Category Filter
                string categorySelected = cmbFilterType.SelectedItem?.ToString() ?? "عرض الكل";
                if (categorySelected == "الحُجّاز الماليين فقط")
                {
                    filters.Add("GuestType = 'حاجز رئيسي'");
                }
                else if (categorySelected == "المرافقين فقط")
                {
                    filters.Add("GuestType = 'مرافق'");
                }

                // 2. Search Text Filter (Booking Reference or Passport Number)
                string searchKeyword = txtSearch.Text.Trim().Replace("'", "''");
                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    // Filter in-memory using PassportNumber or BookingRefs columns
                    filters.Add(string.Format("(PassportNumber LIKE '*{0}*' OR BookingRefs LIKE '*{0}*')", searchKeyword));
                }

                // Apply combined filter with try-catch to prevent silent failures
                try
                {
                    if (filters.Count > 0)
                    {
                        dt.DefaultView.RowFilter = string.Join(" AND ", filters);
                    }
                    else
                    {
                        dt.DefaultView.RowFilter = "";
                    }
                }
                catch
                {
                    // Fallback to empty filter on syntax edge cases to prevent empty grid
                    dt.DefaultView.RowFilter = "";
                }

                ClearSidebar();
            }
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void dgvGuests_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow == null)
            {
                ClearSidebar();
                return;
            }
 
            var row = dgvGuests.CurrentRow;
            string passNum = row.Cells["PassportNumber"].Value?.ToString() ?? "";
            string fullName = row.Cells["FullName"].Value?.ToString() ?? "";
            string gender = row.Cells["Gender"].Value?.ToString() ?? "";
            string phone = row.Cells["Phone"].Value?.ToString() ?? "";
            string guestType = row.Cells["GuestType"].Value?.ToString() ?? "حاجز رئيسي";
            string currentStatus = dgvGuests.Columns.Contains("CurrentStatus") ? (row.Cells["CurrentStatus"].Value?.ToString() ?? "غير مقيم") : "غير مقيم";

            txtFullName.Text = fullName;
            txtPassport.Text = passNum;
            txtPhone.Text = phone;
            txtGender.Text = gender;
            txtCurrentStatus.Text = currentStatus;

            string bookingRef = "-";
            string roomNum = "-";

            try
            {
                // Query most recent room and booking reference for the guest
                string stayQuery = @"
                    SELECT TOP 1 BG.BookingRef, BG.RoomNumber 
                    FROM BookingGuests BG
                    JOIN Bookings B ON BG.BookingRef = B.BookingRef
                    WHERE BG.GuestPassportNumber = @pass
                    ORDER BY B.BookingTimestamp DESC";
                
                var dtStay = await Task.Run(() => DatabaseHelper.ExecuteQuery(stayQuery, new Dictionary<string, object> { { "@pass", passNum } }));
                if (dtStay.Rows.Count > 0)
                {
                    bookingRef = dtStay.Rows[0]["BookingRef"]?.ToString() ?? "-";
                    roomNum = dtStay.Rows[0]["RoomNumber"]?.ToString() ?? "-";
                }
            }
            catch { }

            txtBookingRef.Text = bookingRef;
            txtRoomNumber.Text = roomNum;

            btnBookGuest.Enabled = true;

            // ─── Dynamic Side Profile Layout Handler ───
            if (guestType == "حاجز رئيسي")
            {
                pnlCompanionAlert.Visible = false;

                lblLoyaltyTitle.Visible = true;
                lblVisitsCount.Visible = true;
                lblTotalPaid.Visible = true;

                lblCompanionsTitle.Visible = true;
                dgvCompanions.Visible = true;
                
                var divLoy = pnlSidebar.Controls["divLoyalty"];
                if (divLoy != null) divLoy.Visible = true;

                // Load loyalty stats dynamically from database
                int visits = 0;
                decimal spent = 0;
                DataTable dtCompanions = null;

                try
                {
                    string checkVisitsQuery = "SELECT COUNT(DISTINCT BookingRef) FROM BookingGuests WHERE GuestPassportNumber = @pass";
                    visits = await Task.Run(() => Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkVisitsQuery, new Dictionary<string, object> { { "@pass", passNum } })));
                }
                catch { }

                try
                {
                    string checkSpentQuery = "SELECT ISNULL(SUM(TotalAmount), 0) FROM Bookings WHERE BookingRef IN (SELECT BookingRef FROM BookingGuests WHERE GuestPassportNumber = @pass)";
                    spent = await Task.Run(() => Convert.ToDecimal(DatabaseHelper.ExecuteScalar(checkSpentQuery, new Dictionary<string, object> { { "@pass", passNum } })));
                }
                catch { }

                lblVisitsCount.Text = $"عدد الزيارات السابقة  {visits} زيارات فندقية";
                lblTotalPaid.Text = $"إجمالي المبالغ المدفوعة  {spent:N2} د.ل";

                // Load companions grid from past bookings
                try
                {
                    string companionsQuery = "SELECT FullName AS [المرافق], CompanionPassport AS [جواز المرافق], Gender AS [الجنس] FROM Companions " +
                                             "WHERE GuestPassport = @pass";
                    dtCompanions = await Task.Run(() => DatabaseHelper.ExecuteQuery(companionsQuery, new Dictionary<string, object> { { "@pass", passNum } }));
                }
                catch { }
                dgvCompanions.DataSource = dtCompanions;
            }
            else // "مرافق" Guest Classification
            {
                lblLoyaltyTitle.Visible = false;
                lblVisitsCount.Visible = false;
                lblTotalPaid.Visible = false;

                lblCompanionsTitle.Visible = false;
                dgvCompanions.Visible = false;

                var divLoy = pnlSidebar.Controls["divLoyalty"];
                if (divLoy != null) divLoy.Visible = false;

                // Perform Booker lookup dynamically to identify the main guest
                string primaryBookerName = "غير معروف";
                try
                {
                    string bookerQuery = @"
                        SELECT TOP 1 G.FullName FROM Guests G
                        JOIN BookingGuests BG ON G.PassportNumber = BG.GuestPassport
                        WHERE BG.GuestPassportNumber = @pass
                        ORDER BY BG.BookingTimestamp DESC";
                    object obj = await Task.Run(() => DatabaseHelper.ExecuteScalar(bookerQuery, new Dictionary<string, object> { { "@pass", passNum } }));
                    if (obj != null && obj != DBNull.Value)
                    {
                        primaryBookerName = obj.ToString();
                    }
                }
                catch { }

                lblCompanionAlertText.Text = $"⚠️ تنبيه النزيل\nهذا النزيل مسجل حالياً كمرافق في الحجز التابع للنزيل الرئيسي\n👤  [ {primaryBookerName} ]";
                pnlCompanionAlert.Visible = true;
            }
        }

        private void ClearSidebar()
        {
            txtFullName.Clear();
            txtPassport.Clear();
            txtPhone.Clear();
            txtGender.Clear();
            txtCurrentStatus.Clear();
            txtBookingRef.Clear();
            txtRoomNumber.Clear();

            lblVisitsCount.Text = "عدد الزيارات السابقة  -";
            lblTotalPaid.Text = "إجمالي المبالغ المدفوعة  -";

            dgvCompanions.DataSource = null;
            pnlCompanionAlert.Visible = false;

            lblLoyaltyTitle.Visible = true;
            lblVisitsCount.Visible = true;
            lblTotalPaid.Visible = true;
            lblCompanionsTitle.Visible = true;
            dgvCompanions.Visible = true;

            var divLoy = pnlSidebar.Controls["divLoyalty"];
            if (divLoy != null) divLoy.Visible = true;

            btnBookGuest.Enabled = false;
        }

        private async void btnBookGuest_Click(object sender, EventArgs e)
        {
            if (dgvGuests.CurrentRow == null) return;
 
            var row = dgvGuests.CurrentRow;
            string guestType = row.Cells["GuestType"].Value?.ToString() ?? "حاجز رئيسي";
            string passNum = txtPassport.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string gender = txtGender.Text.Trim();

            Guest prefilled;

            if (guestType == "حاجز رئيسي")
            {
                prefilled = new Guest
                {
                    DocNumber = passNum,
                    FullName = fullName,
                    PhoneNumber = phone,
                    Gender = gender
                };
            }
            else // "مرافق"
            {
                prefilled = new Guest
                {
                    DocNumber = passNum,
                    FullName = fullName,
                    PhoneNumber = "", // Empty phone to trigger validation check inside BookingWizardForm step 3
                    Gender = gender
                };

                MessageBox.Show($"سيتم ترقية النزيل ({fullName}) من مرافق سابق إلى حاجز رئيسي مستقل.\n\nيرجى استكمال البيانات وإدخال رقم هاتف جديد له في شاشة معالج الحجوزات لتفعيل حسابه.", "عملية ترقية مرافق فندقي", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }

            using (var wizard = new BookingWizardForm(prefilled))
            {
                if (wizard.ShowDialog() == DialogResult.OK)
                {
                    await LoadGuestsDataAsync(); 
                }
            }
        }
    }
}
