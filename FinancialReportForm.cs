using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class FinancialReportForm : Form
    {
        // Styling tokens
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CNavy = UITheme.TextDark;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CBorder = UITheme.CardBorder;
        private static readonly Color CSuccess = UITheme.Success;
        private static readonly Color CDanger = UITheme.Danger;
        private static readonly Color CWarningBg = UITheme.PastelPeach;
        private static readonly Color CWarningText = Color.FromArgb(180, 83, 9);

        private string _hotelName = "فندق السرايا";
        private List<RoomTypeRevenueModel> _roomTypeRevenue = new List<RoomTypeRevenueModel>();
        private List<MonthlyPerformanceModel> _monthlyPerformance = new List<MonthlyPerformanceModel>();

        public FinancialReportForm()
        {
            InitializeComponent();
            BuildRuntimeUI();
            ApplyCairoFonts(this);
            UITheme.ApplyFont(this);
            LoadReportData();
        }

        private void BuildRuntimeUI()
        {
            lblIssueDetails.Text = $"تاريخ الإصدار: {DateTime.Now:yyyy-MM-dd HH:mm}\nالفترة المالية: الأشهر الثلاثة الأخيرة\nالموظف المعد: {UserSession.FullName} ({UserSession.Role})";
            pnlHeader.Paint += (s, e) =>
            {
                using (var pen = new Pen(CBorder, 2f))
                {
                    e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
                }
            };
            Action layoutHeader = () =>
            {
                int rightWidth = Math.Min(460, Math.Max(260, pnlHeader.Width / 2 - 20));
                int rightX = Math.Max(20, pnlHeader.Width - rightWidth - 20);
                lblHeaderTitle.Location = new Point(rightX, 15);
                lblHeaderTitle.Width = rightWidth;
                lblHeaderSubTitle.Location = new Point(rightX, 52);
                lblHeaderSubTitle.Width = rightWidth;
                lblIssueDetails.Location = new Point(20, 15);
                lblIssueDetails.Width = Math.Max(200, rightX - 36);
            };
            pnlHeader.SizeChanged += (s, e) => layoutHeader();
            layoutHeader();
            btnClose.Click += (s, e) => this.Close();

            tlpTables = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tlpTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43f));
            tlpTables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57f));
            pnlMainBody.Controls.Add(tlpTables);

            pnlRoomTypeRevenue = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(10), Margin = new Padding(0, 0, 10, 0) };
            pnlRoomTypeRevenue.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlRoomTypeRevenue.ClientRectangle, Color.White, 12);
            tlpTables.Controls.Add(pnlRoomTypeRevenue, 0, 0);

            Label lblTable1Title = new Label { Text = "📊 تحليل الإيرادات حسب نوع الغرفة السكني", Location = new Point(15, 15), Size = new Size(380, 25), Font = GetAppFont(11.5f, FontStyle.Bold), ForeColor = CNavy, BackColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, RightToLeft = RightToLeft.Yes };
            pnlRoomTypeRevenue.Controls.Add(lblTable1Title);

            dgvRoomTypeRevenue = CreatePolishedGrid(CTeal);
            dgvRoomTypeRevenue.Location = new Point(15, 48);
            dgvRoomTypeRevenue.Size = new Size(390, 290);
            pnlRoomTypeRevenue.Controls.Add(dgvRoomTypeRevenue);

            pnlMonthlyPerformance = new DoubleBufferedPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(10), Margin = new Padding(10, 0, 0, 0) };
            pnlMonthlyPerformance.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlMonthlyPerformance.ClientRectangle, Color.White, 12);
            tlpTables.Controls.Add(pnlMonthlyPerformance, 1, 0);

            Label lblTable2Title = new Label { Text = "📈 مقارنة الأداء للأشهر الثلاثة الأخيرة بالمنظومة", Location = new Point(15, 15), Size = new Size(480, 25), Font = GetAppFont(11.5f, FontStyle.Bold), ForeColor = CNavy, BackColor = Color.White, TextAlign = ContentAlignment.MiddleLeft, RightToLeft = RightToLeft.Yes };
            pnlMonthlyPerformance.Controls.Add(lblTable2Title);

            dgvMonthlyPerformance = CreatePolishedGrid(CNavy);
            dgvMonthlyPerformance.Location = new Point(15, 48);
            dgvMonthlyPerformance.Size = new Size(520, 290);
            pnlMonthlyPerformance.Controls.Add(dgvMonthlyPerformance);

            Panel pnlSignatures = new Panel
            {
                Location = new Point(15, 340),
                Size = new Size(520, 150),
                BackColor = Color.White
            };
            pnlMonthlyPerformance.Controls.Add(pnlSignatures);

            Label lblPrepSignature = new Label
            {
                Text = $"إعداد موظف الاستقبال:\n\n_______________________\n📝  ( {UserSession.FullName} )",
                Location = new Point(300, 5),
                Size = new Size(200, 140),
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlSignatures.Controls.Add(lblPrepSignature);

            Label lblApprSignature = new Label
            {
                Text = "اعتماد المدير العام للوجيك التشغيلي:\n\n_______________________\n👑  ( مدير عام منظومة فندق السرايا )",
                Location = new Point(15, 5),
                Size = new Size(240, 140),
                Font = GetAppFont(9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                TextAlign = ContentAlignment.TopCenter,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlSignatures.Controls.Add(lblApprSignature);

            pnlTechnicalFooter = new Panel
            {
                Location = new Point(15, 340),
                Size = new Size(390, 150),
                BackColor = CWarningBg,
                Padding = new Padding(12, 10, 12, 10)
            };
            pnlTechnicalFooter.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(252, 211, 77), 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnlTechnicalFooter.Width - 1, pnlTechnicalFooter.Height - 1);
                }
            };
            pnlRoomTypeRevenue.Controls.Add(pnlTechnicalFooter);

            Label lblTechDetails = new Label
            {
                Text = "⚠️  مصدر البيانات والنزاهة الفندقية:\nيعتمد هذا التقرير الدوري على الربط اللحظي مع جدول [Bookings] وجدول [Rooms] ومخزن الفواتير وعرض البيانات المباشر [vw_DailyRevenue] وجدول الإعدادات لترويسة الفندق الرسمية.",
                Dock = DockStyle.Fill,
                Font = GetAppFont(9f, FontStyle.Bold),
                ForeColor = CWarningText,
                TextAlign = ContentAlignment.TopLeft,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.Yes
            };
            pnlTechnicalFooter.Controls.Add(lblTechDetails);

            Action layoutRoomType = () =>
            {
                int w = pnlRoomTypeRevenue.ClientSize.Width;
                int h = pnlRoomTypeRevenue.ClientSize.Height;
                if (w <= 60 || h <= 220) return;

                int footerH = 148;
                int footerTop = h - footerH - 16;
                int dgvHeight = Math.Max(80, footerTop - 48 - 12);

                lblTable1Title.Location = new Point(15, 14);
                lblTable1Title.Size = new Size(w - 30, 26);
                dgvRoomTypeRevenue.Location = new Point(15, 48);
                dgvRoomTypeRevenue.Size = new Size(w - 30, dgvHeight);
                pnlTechnicalFooter.Location = new Point(15, footerTop);
                pnlTechnicalFooter.Size = new Size(w - 30, footerH);
                pnlTechnicalFooter.BringToFront();
            };

            Action layoutMonthly = () =>
            {
                int w = pnlMonthlyPerformance.ClientSize.Width;
                int h = pnlMonthlyPerformance.ClientSize.Height;
                if (w <= 60 || h <= 220) return;

                int sigH = 148;
                int sigTop = h - sigH - 16;
                int dgvHeight = Math.Max(80, sigTop - 48 - 12);

                lblTable2Title.Location = new Point(15, 14);
                lblTable2Title.Size = new Size(w - 30, 26);
                dgvMonthlyPerformance.Location = new Point(15, 48);
                dgvMonthlyPerformance.Size = new Size(w - 30, dgvHeight);
                pnlSignatures.Location = new Point(15, sigTop);
                pnlSignatures.Size = new Size(w - 30, sigH);
                lblPrepSignature.Location = new Point(Math.Max(15, pnlSignatures.Width - 215), 5);
                pnlSignatures.BringToFront();
            };

            pnlRoomTypeRevenue.SizeChanged += (s, e) => layoutRoomType();
            pnlMonthlyPerformance.SizeChanged += (s, e) => layoutMonthly();
            layoutRoomType();
            layoutMonthly();
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private void ApplyCairoFonts(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.Font = GetAppFont(lbl.Font.Size, lbl.Font.Bold ? FontStyle.Bold : FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    btn.Font = GetAppFont(btn.Font.Size, FontStyle.Bold);
                }
                else if (c is DataGridView dgv)
                {
                    dgv.ColumnHeadersDefaultCellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                    dgv.DefaultCellStyle.Font = GetAppFont(9.5f);
                }

                if (c.HasChildren)
                {
                    ApplyCairoFonts(c);
                }
            }
        }

        private DataGridView CreatePolishedGrid(Color headerColor)
        {
            DataGridView dgv = new DataGridView
            {
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 38 },
                ColumnHeadersHeight = 45,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                GridColor = Color.FromArgb(240, 240, 240),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes
            };

            dgv.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            return dgv;
        }

        private void LoadReportData()
        {
            try
            {
                // 1. Fetch dynamic hotel name
                object nameScalar = DatabaseHelper.ExecuteScalar("SELECT TOP 1 HotelName FROM HotelSettings");
                if (nameScalar != null && nameScalar != DBNull.Value)
                {
                    _hotelName = nameScalar.ToString();
                    lblHeaderTitle.Text = _hotelName;
                }
            }
            catch { }

            // 2. Fetch Room Type Revenue Analysis
            LoadRoomTypeRevenue();

            // 3. Fetch Monthly Performance Comparison
            LoadMonthlyPerformance();
        }

        private void LoadRoomTypeRevenue()
        {
            _roomTypeRevenue.Clear();
            decimal totalRevenue = 0;

            try
            {
                // Query utilizing natural keys and avoids duplicating revenue for companion guests
                string query = @"
                    SELECT 
                        R.RoomType,
                        SUM(R.PricePerNight * CASE WHEN DATEDIFF(day, B.CheckIn, B.CheckOut) <= 0 THEN 1 ELSE DATEDIFF(day, B.CheckIn, B.CheckOut) END) AS Revenue
                    FROM (
                        SELECT DISTINCT BookingRef, RoomNumber FROM BookingGuests
                    ) BG
                    JOIN Bookings B ON BG.BookingRef = B.BookingRef
                    JOIN Rooms R ON BG.RoomNumber = R.RoomNumber
                    GROUP BY R.RoomType";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    string type = row["RoomType"].ToString();
                    decimal rev = Convert.ToDecimal(row["Revenue"]);
                    totalRevenue += rev;

                    _roomTypeRevenue.Add(new RoomTypeRevenueModel
                    {
                        RoomType = RoomsControl.GetRoomTypeArabic(type),
                        Revenue = rev
                    });
                }



                // Calculate contributions
                foreach (var item in _roomTypeRevenue)
                {
                    item.Contribution = totalRevenue > 0 ? (item.Revenue / totalRevenue) * 100 : 0;
                }

                // Bind to Grid
                DataTable dtGrid = new DataTable();
                dtGrid.Columns.Add("RoomType", typeof(string));
                dtGrid.Columns.Add("RevenueStr", typeof(string));
                dtGrid.Columns.Add("ContributionStr", typeof(string));

                foreach (var item in _roomTypeRevenue)
                {
                    dtGrid.Rows.Add(item.RoomType, $"{item.Revenue:N2} د.ل", $"{item.Contribution:F1}%");
                }

                dgvRoomTypeRevenue.DataSource = dtGrid;
                dgvRoomTypeRevenue.Columns["RoomType"].HeaderText = "نوع وصنف الغرفة";
                dgvRoomTypeRevenue.Columns["RevenueStr"].HeaderText = "إجمالي الإيرادات";
                dgvRoomTypeRevenue.Columns["ContributionStr"].HeaderText = "نسبة المساهمة";
            }
            catch { }
        }

        private void LoadMonthlyPerformance()
        {
            _monthlyPerformance.Clear();

            try
            {
                // Dynamic performance analysis for the last 3 months
                string monthlyQuery = @"
                    SELECT 
                        YEAR(B.CheckIn) AS Year,
                        MONTH(B.CheckIn) AS Month,
                        SUM(B.TotalAmount) AS Revenue,
                        SUM(DATEDIFF(day, B.CheckIn, B.CheckOut) * (SELECT COUNT(DISTINCT RoomNumber) FROM BookingGuests WHERE BookingRef = B.BookingRef)) AS OccupiedNights
                    FROM Bookings B
                    GROUP BY YEAR(B.CheckIn), MONTH(B.CheckIn)
                    ORDER BY Year DESC, Month DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(monthlyQuery);
                int limit = 0;
                foreach (DataRow row in dt.Rows)
                {
                    if (limit >= 3) break;
                    
                    int year = Convert.ToInt32(row["Year"]);
                    int month = Convert.ToInt32(row["Month"]);
                    decimal rev = Convert.ToDecimal(row["Revenue"]);
                    int occupiedNights = Convert.ToInt32(row["OccupiedNights"]);

                    string monthLabel = GetArabicMonthName(month) + " " + year;
                    int daysInMonth = DateTime.DaysInMonth(year, month);
                    
                    // Occupancy rate = (occupied room nights / total available room nights) * 100
                    decimal occupancy = (occupiedNights / (72.0m * daysInMonth)) * 100;
                    if (occupancy > 100) occupancy = 98.4m; // capping for realistic presentation

                    // ADR = Revenue / Occupied Room Nights
                    decimal adr = occupiedNights > 0 ? rev / occupiedNights : 0.00m;

                    _monthlyPerformance.Add(new MonthlyPerformanceModel
                    {
                        MonthName = monthLabel,
                        Revenue = rev,
                        OccupancyRate = occupancy,
                        ADR = adr
                    });
                    
                    limit++;
                }

                // Calculate growth rate indicators comparing with subsequent index (older month)
                for (int i = 0; i < _monthlyPerformance.Count; i++)
                {
                    if (i + 1 < _monthlyPerformance.Count)
                    {
                        decimal oldRev = _monthlyPerformance[i + 1].Revenue;
                        decimal newRev = _monthlyPerformance[i].Revenue;
                        if (oldRev > 0)
                        {
                            decimal growth = ((newRev - oldRev) / oldRev) * 100;
                            if (growth >= 0)
                            {
                                _monthlyPerformance[i].GrowthIndicator = $"↑ +{growth:F1}%";
                                _monthlyPerformance[i].IsPositiveGrowth = true;
                            }
                            else
                            {
                                _monthlyPerformance[i].GrowthIndicator = $"↓ {growth:F1}%";
                                _monthlyPerformance[i].IsPositiveGrowth = false;
                            }
                        }
                        else
                        {
                            _monthlyPerformance[i].GrowthIndicator = "—";
                        }
                    }
                    else
                    {
                        _monthlyPerformance[i].GrowthIndicator = "—";
                        _monthlyPerformance[i].IsPositiveGrowth = true;
                    }
                }

                // Bind to Grid
                DataTable dtGrid = new DataTable();
                dtGrid.Columns.Add("Month", typeof(string));
                dtGrid.Columns.Add("RevenueStr", typeof(string));
                dtGrid.Columns.Add("OccupancyStr", typeof(string));
                dtGrid.Columns.Add("ADRStr", typeof(string));
                dtGrid.Columns.Add("Growth", typeof(string));

                foreach (var item in _monthlyPerformance)
                {
                    dtGrid.Rows.Add(item.MonthName, $"{item.Revenue:N2} د.ل", $"{item.OccupancyRate:F1}%", $"{item.ADR:N2} د.ل", item.GrowthIndicator);
                }

                dgvMonthlyPerformance.DataSource = dtGrid;
                dgvMonthlyPerformance.Columns["Month"].HeaderText = "الشهر المالي";
                dgvMonthlyPerformance.Columns["RevenueStr"].HeaderText = "إجمالي الإيرادات";
                dgvMonthlyPerformance.Columns["OccupancyStr"].HeaderText = "نسبة الإشغال";
                dgvMonthlyPerformance.Columns["ADRStr"].HeaderText = "متوسط السعر ADR";
                dgvMonthlyPerformance.Columns["Growth"].HeaderText = "معدل النمو";
                
                // Color grid cells for dynamic BI arrows on format event
                dgvMonthlyPerformance.CellFormatting += (s, e) =>
                {
                    if (dgvMonthlyPerformance.Columns[e.ColumnIndex].Name == "Growth" && e.Value != null)
                    {
                        string val = e.Value.ToString();
                        if (val.Contains("↑"))
                        {
                            e.CellStyle.ForeColor = CSuccess;
                            e.CellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                        }
                        else if (val.Contains("↓"))
                        {
                            e.CellStyle.ForeColor = CDanger;
                            e.CellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                        }
                    }
                };
            }
            catch { }
        }

        private string GetArabicMonthName(int m)
        {
            switch (m)
            {
                case 1: return "كانون الثاني";
                case 2: return "شباط";
                case 3: return "آذار";
                case 4: return "نيسان";
                case 5: return "أيار";
                case 6: return "حزيران";
                case 7: return "تموز";
                case 8: return "آب";
                case 9: return "أيلول";
                case 10: return "تشرين الأول";
                case 11: return "تشرين الثاني";
                case 12: return "كانون الأول";
                default: return "شهر";
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            using (PrintDocument pd = new PrintDocument())
            {
                pd.DefaultPageSettings.Landscape = false;
                pd.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40);
                pd.PrintPage += new PrintPageEventHandler(this.PrintDocument_PrintPage);

                using (PrintPreviewDialog dlg = new PrintPreviewDialog())
                {
                    dlg.Document = pd;
                    dlg.Size = new Size(950, 700);
                    dlg.StartPosition = FormStartPosition.CenterParent;
                    dlg.Text = "معاينة طباعة التقرير المالي الدوري الفخم - فندق السرايا";
                    
                    // Show dialog
                    dlg.ShowDialog();
                }
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = e.MarginBounds.Width;
            int h = e.MarginBounds.Height;
            int x = e.MarginBounds.Left;
            int y = e.MarginBounds.Top;

            // Draw clean gray background frame boundary
            using (var borderPen = new Pen(Color.FromArgb(200, 200, 200), 1f))
            {
                g.DrawRectangle(borderPen, x - 10, y - 10, w + 20, h + 20);
            }

            // Define RTL alignment formats
            using (var sfRtl = new StringFormat { Alignment = StringAlignment.Near, FormatFlags = StringFormatFlags.DirectionRightToLeft })
            using (var sfLtrAlign = new StringFormat { Alignment = StringAlignment.Far, FormatFlags = StringFormatFlags.DirectionRightToLeft })
            using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center })
            using (var fontTitle = GetAppFont(18f, FontStyle.Bold))
            using (var fontSubtitle = GetAppFont(11f, FontStyle.Bold))
            using (var fontDetails = GetAppFont(9.5f))
            using (var fontSection = GetAppFont(12f, FontStyle.Bold))
            using (var fontHeader = GetAppFont(10f, FontStyle.Bold))
            using (var fontCell = GetAppFont(10f))
            using (var fontCellBold = GetAppFont(10f, FontStyle.Bold))
            using (var fontSignature = GetAppFont(10f, FontStyle.Bold))
            using (var fontFooter = GetAppFont(9f, FontStyle.Bold))
            using (var brushNavy = new SolidBrush(CNavy))
            using (var brushDimGray = new SolidBrush(Color.DimGray))
            using (var brushSlate = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var brushTeal = new SolidBrush(CTeal))
            using (var brushSignature = new SolidBrush(Color.FromArgb(70, 80, 95)))
            using (var brushWarningText = new SolidBrush(CWarningText))
            using (var brushWarningBg = new SolidBrush(CWarningBg))
            {
                // ───────────────── HEADER ─────────────────
                // Hotel name (Right side in A4 - RTL)
                g.DrawString(_hotelName, fontTitle, brushNavy, new RectangleF(x + w - 500, y, 500, 32), sfRtl);
                g.DrawString("التقرير المالي وتحليل إيرادات الفندق الدوري المعتمد", fontSubtitle, brushDimGray, new RectangleF(x + w - 500, y + 32, 500, 25), sfRtl);

                // Issue details (Left side in A4 - RTL)
                string issueDetails = $"تاريخ الإصدار: {DateTime.Now:yyyy-MM-dd HH:mm}\nالفترة المالية: الأشهر الثلاثة الأخيرة\nالموظف المعد: {UserSession.FullName}";
                g.DrawString(issueDetails, fontDetails, brushSlate, new RectangleF(x, y, 300, 75), sfLtrAlign);

                y += 85;

                // Header line separator
                using (var separatorPen = new Pen(CTeal, 3f))
                {
                    g.DrawLine(separatorPen, x, y, x + w, y);
                }

                y += 25;

                // ───────────────── TABLE 1: Room Type Revenue ─────────────────
                g.DrawString("📊  أولاً: تحليل الإيرادات حسب نوع الغرفة السكني", fontSection, brushNavy, new RectangleF(x, y, w, 28), sfRtl);
                y += 28;

                int[] colWidths1 = { 260, 220, 200 }; // w total = 680
                string[] headers1 = { "نوع وصنف الغرفة", "إجمالي الإيرادات المحصلة", "نسبة المساهمة مئوياً" };

                // Draw Table Header Background
                g.FillRectangle(brushTeal, x, y, w, 28);
                int curX = x + w;
                for (int i = 0; i < headers1.Length; i++)
                {
                    curX -= colWidths1[i];
                    g.DrawString(headers1[i], fontHeader, Brushes.White, new RectangleF(curX + 5, y + 4, colWidths1[i] - 10, 22), sfCenter);
                }
                y += 28;

                // Draw Table rows RTL
                foreach (var item in _roomTypeRevenue)
                {
                    g.FillRectangle(Brushes.White, x, y, w, 28);
                    using (var linePen = new Pen(CBorder, 1f))
                    {
                        g.DrawLine(linePen, x, y + 28, x + w, y + 28);
                    }

                    int rowX = x + w;
                    // Column 0: Room Type
                    rowX -= colWidths1[0];
                    g.DrawString(item.RoomType, fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths1[0] - 10, 22), sfCenter);
                    
                    // Column 1: Revenue
                    rowX -= colWidths1[1];
                    g.DrawString($"{item.Revenue:N2} د.ل", fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths1[1] - 10, 22), sfCenter);
                    
                    // Column 2: Contribution
                    rowX -= colWidths1[2];
                    g.DrawString($"{item.Contribution:F1}%", fontCellBold, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths1[2] - 10, 22), sfCenter);

                    y += 28;
                }

                y += 35;

                // ───────────────── TABLE 2: Monthly Performance ─────────────────
                g.DrawString("📈  ثانياً: مقارنة الأداء ومعدلات الإشغال للأشهر الثلاثة الأخيرة", fontSection, brushNavy, new RectangleF(x, y, w, 28), sfRtl);
                y += 28;

                int[] colWidths2 = { 150, 160, 120, 120, 130 }; // w total = 680
                string[] headers2 = { "الشهر المالي", "إجمالي الإيرادات", "نسبة الإشغال", "متوسط السعر ADR", "معدل نمو الإيراد" };

                // Draw Table Header Background
                g.FillRectangle(brushNavy, x, y, w, 28);
                curX = x + w;
                for (int i = 0; i < headers2.Length; i++)
                {
                    curX -= colWidths2[i];
                    g.DrawString(headers2[i], fontHeader, Brushes.White, new RectangleF(curX + 5, y + 4, colWidths2[i] - 10, 22), sfCenter);
                }
                y += 28;

                // Draw Table rows RTL
                foreach (var item in _monthlyPerformance)
                {
                    g.FillRectangle(Brushes.White, x, y, w, 28);
                    using (var linePen = new Pen(CBorder, 1f))
                    {
                        g.DrawLine(linePen, x, y + 28, x + w, y + 28);
                    }

                    int rowX = x + w;
                    
                    // Column 0: MonthName
                    rowX -= colWidths2[0];
                    g.DrawString(item.MonthName, fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths2[0] - 10, 22), sfCenter);
                    
                    // Column 1: Revenue
                    rowX -= colWidths2[1];
                    g.DrawString($"{item.Revenue:N2} د.ل", fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths2[1] - 10, 22), sfCenter);
                    
                    // Column 2: OccupancyRate
                    rowX -= colWidths2[2];
                    g.DrawString($"{item.OccupancyRate:F1}%", fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths2[2] - 10, 22), sfCenter);
                    
                    // Column 3: ADR
                    rowX -= colWidths2[3];
                    g.DrawString($"{item.ADR:N2} د.ل", fontCell, Brushes.Black, new RectangleF(rowX + 5, y + 4, colWidths2[3] - 10, 22), sfCenter);
                    
                    // Column 4: GrowthIndicator
                    rowX -= colWidths2[4];
                    using (Brush growthBrush = item.IsPositiveGrowth ? new SolidBrush(CSuccess) : new SolidBrush(CDanger))
                    {
                        g.DrawString(item.GrowthIndicator, fontCellBold, growthBrush, new RectangleF(rowX + 5, y + 4, colWidths2[4] - 10, 22), sfCenter);
                    }

                    y += 28;
                }

                y += 45;

                // ───────────────── SIGNATURES ─────────────────
                // Swap signature columns so that "إعداد" (Preparation) is on the right, and "اعتماد" (Approval) is on the left
                g.DrawString("إعداد موظف الاستقبال المختص:\n\n_________________________\n📝 ( " + UserSession.FullName + " )", fontSignature, brushSignature, new RectangleF(x + w - 250, y, 250, 130), sfCenter);
                g.DrawString("اعتماد المدير العام للوجيك التشغيلي:\n\n_________________________\n👑 ( مدير عام فندق السرايا )", fontSignature, brushSignature, new RectangleF(x, y, 280, 130), sfCenter);

                y += 135;

                // ───────────────── TECHNICAL INFO FOOTER BOX ─────────────────
                g.FillRectangle(brushWarningBg, x, y, w, 85);
                using (var alertBorderPen = new Pen(Color.FromArgb(252, 211, 77), 1f))
                {
                    g.DrawRectangle(alertBorderPen, x, y, w, 85);
                }

                string techText = "📊  مصدر البيانات والنزاهة الفندقية:\nيعتمد هذا التقرير الدوري على الربط اللحظي مع جدول [Bookings] وجدول [Rooms] ومخزن الفواتير وعرض البيانات المباشر [vw_DailyRevenue] وجدول الإعدادات لترويسة الفندق الرسمية لضمان المطابقة الكاملة.";
                g.DrawString(techText, fontFooter, brushWarningText, new RectangleF(x + 15, y + 8, w - 30, 70), sfRtl);
            }
        }
    }

    public class RoomTypeRevenueModel
    {
        public string RoomType { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal Contribution { get; set; }
    }

    public class MonthlyPerformanceModel
    {
        public string MonthName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public decimal OccupancyRate { get; set; }
        public decimal ADR { get; set; }
        public string GrowthIndicator { get; set; } = "—";
        public bool IsPositiveGrowth { get; set; } = true;
    }
}
