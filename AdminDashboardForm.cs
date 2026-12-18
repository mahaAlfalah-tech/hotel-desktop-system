using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class AdminDashboardForm : Form
    {
        // Styling tokens
        private static readonly Color CTeal = UITheme.PrimaryTeal;
        private static readonly Color CBg = UITheme.PageBg;
        private static readonly Color CCardBg = UITheme.CardBg;
        private static readonly Color CBorder = UITheme.CardBorder;
        private static readonly Color CPrimary = UITheme.PrimaryTeal;
        private static readonly Color CSuccess = UITheme.Success;
        private static readonly Color CWarning = UITheme.Warning;
        private static readonly Color CDanger = UITheme.Danger;
        private static readonly Color CInfo = UITheme.Info;

        private readonly ToolTip _roomToolTip = new ToolTip();
        private readonly Dictionary<int, string> _lastRoomStatuses = new Dictionary<int, string>();
        private bool _isLoadingStats = false;

        public AdminDashboardForm()
        {
            InitializeComponent();
            BuildRuntimeUI();
            UITheme.EnableDoubleBuffer(this);
            UITheme.EnableDoubleBuffer(pnlParentScroll);
            UITheme.EnableDoubleBuffer(pnlRoomMatrixContainer);
            UITheme.EnableDoubleBuffer(flpRoomRows);
            SetupAppFont(this);
            UITheme.ApplyFont(this);

            this.Load += async (s, e) => {
                await LoadLiveStatisticsAsync();
            };

            // Refresh timer for current time & live statistics every 20 seconds
            tmrDateTime = new Timer { Interval = 20000 };
            tmrDateTime.Tick += async (s, e) =>
            {
                if (!this.Visible || this.IsDisposed) return;
                lblHeaderDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  •  HH:mm");
                await LoadLiveStatisticsAsync();
            };
            tmrDateTime.Start();
        }

        private void BuildRuntimeUI()
        {
            lblHeaderDate.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy  •  HH:mm");
            pnlTopBar.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.CardBorder, 1f))
                {
                    e.Graphics.DrawLine(pen, 0, pnlTopBar.Height - 1, pnlTopBar.Width, pnlTopBar.Height - 1);
                }
            };

            btnNotifications = new Button
            {
                Text = "🔔   الإشعارات",
                Size = new Size(125, 42),
                Location = new Point(160, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.SoftTintBg,
                ForeColor = UITheme.TextDark,
                Cursor = Cursors.Hand
            };
            btnNotifications.FlatAppearance.BorderSize = 0;
            btnNotifications.FlatAppearance.MouseOverBackColor = UITheme.PastelCyan;
            UITheme.ApplyRoundedCorners(btnNotifications, 10);
            btnNotifications.Click += btnNotifications_Click;
            pnlTopBar.Controls.Add(btnNotifications);

            btnFinancialReport = new Button
            {
                Text = "📊   التقرير المالي",
                Size = new Size(150, 42),
                Location = new Point(295, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.PrimaryTeal,
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnFinancialReport.FlatAppearance.BorderSize = 0;
            btnFinancialReport.FlatAppearance.MouseOverBackColor = UITheme.PrimaryDark;
            UITheme.ApplyRoundedCorners(btnFinancialReport, 10);
            btnFinancialReport.Click += btnFinancialReport_Click;
            pnlTopBar.Controls.Add(btnFinancialReport);

            pnlProfile = new Panel
            {
                Size = new Size(135, 42),
                Location = new Point(15, 11),
                BackColor = UITheme.SoftTintBg,
                Cursor = Cursors.Hand
            };
            UITheme.ApplyRoundedCorners(pnlProfile, 10);
            pnlProfile.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var pen = new Pen(UITheme.CardBorder, 1f))
                using (var path = BookingsListForm.GetRoundedRectPath(new Rectangle(0, 0, pnlProfile.Width - 1, pnlProfile.Height - 1), 10))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };
            pnlProfile.Click += pnlProfile_Click;

            lblProfileText = new Label
            {
                Text = $"👤  {UserSession.FullName}",
                Dock = DockStyle.Fill,
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblProfileText.Click += pnlProfile_Click;
            pnlProfile.Controls.Add(lblProfileText);
            pnlTopBar.Controls.Add(pnlProfile);

            pnlTopBar.SizeChanged += (s, e) =>
            {
                lblHeaderTitle.Location = new Point(pnlTopBar.Width - 320, 6);
                lblHeaderDate.Location = new Point(pnlTopBar.Width - 320, 40);
            };

            pnlBodyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(14, 10, 14, 14),
                Height = 620,
                BackColor = Color.Transparent
            };
            pnlBodyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96f));
            pnlBodyLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 276f));
            pnlBodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            pnlParentScroll.Controls.Add(pnlBodyLayout);
            pnlBodyLayout.BringToFront();

            Action syncBodyHeight = () =>
            {
                int avail = pnlParentScroll.ClientSize.Height - pnlTopBar.Height;
                int targetH = Math.Max(610, avail);
                if (pnlBodyLayout.Height != targetH)
                {
                    pnlBodyLayout.Height = targetH;
                }
            };
            pnlParentScroll.SizeChanged += (s, e) => syncBodyHeight();
            this.Shown += (s, e) => syncBodyHeight();

            pnlKpis = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 8)
            };
            pnlKpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            pnlKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            pnlBodyLayout.Controls.Add(pnlKpis, 0, 0);

            cardRevenue = CreateKpiCard("إيرادات اليوم 💵", "0.00 د.ل", UITheme.Turquoise, cardRevenue_Click, UITheme.Turquoise);
            cardOccupied = CreateKpiCard("الغرف المشغولة 🛏️", "0 / 72", UITheme.TextDark, cardOccupied_Click, UITheme.PastelBlue);
            cardBookings = CreateKpiCard("حجوزات اليوم 📅", "قادمون: 0 | مغادرون: 0", UITheme.CoralAccent, cardBookings_Click, UITheme.PastelPeach);
            cardMaintenance = CreateKpiCard("طلبات صيانة نشطة 🔧", "0 بلاغ نشط", UITheme.Success, cardMaintenance_Click, UITheme.PastelMint);

            pnlKpis.Controls.Add(cardRevenue, 0, 0);
            pnlKpis.Controls.Add(cardOccupied, 1, 0);
            pnlKpis.Controls.Add(cardBookings, 2, 0);
            pnlKpis.Controls.Add(cardMaintenance, 3, 0);

            pnlRoomMatrixContainer = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(12)
            };
            pnlRoomMatrixContainer.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, pnlRoomMatrixContainer.Width, pnlRoomMatrixContainer.Height), Color.White, 16);
            };
            pnlBodyLayout.Controls.Add(pnlRoomMatrixContainer, 0, 1);

            Label lblMatrixTitle = new Label
            {
                Text = "🏨 خريطة الغرف",
                Location = new Point(pnlRoomMatrixContainer.Width - 220, 15),
                Size = new Size(200, 30),
                Font = GetAppFont(11.5f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            pnlRoomMatrixContainer.Controls.Add(lblMatrixTitle);

            FlowLayoutPanel flpLegend = new FlowLayoutPanel
            {
                Location = new Point(pnlRoomMatrixContainer.Width - 840, 15),
                Size = new Size(600, 25),
                FlowDirection = FlowDirection.RightToLeft,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };
            flpLegend.Controls.Add(CreateLegendIndicator("متاحة", CInfo));
            flpLegend.Controls.Add(CreateLegendIndicator("مشغولة", CSuccess));
            flpLegend.Controls.Add(CreateLegendIndicator("تحت التنظيف", CWarning));
            flpLegend.Controls.Add(CreateLegendIndicator("تحت الصيانة", CDanger));
            pnlRoomMatrixContainer.Controls.Add(flpLegend);

            pnlRoomMatrixContainer.SizeChanged += (s, e) =>
            {
                lblMatrixTitle.Location = new Point(pnlRoomMatrixContainer.Width - 220, 15);
                flpLegend.Location = new Point(pnlRoomMatrixContainer.Width - 840, 15);
            };

            flpRoomRows = new FlowLayoutPanel
            {
                Location = new Point(15, 44),
                Size = new Size(pnlRoomMatrixContainer.Width - 30, pnlRoomMatrixContainer.Height - 58),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlRoomMatrixContainer.Controls.Add(flpRoomRows);

            pnlBottomGrids = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0, 0, 0, 2)
            };
            pnlBottomGrids.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            pnlBottomGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
            pnlBottomGrids.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
            pnlBodyLayout.Controls.Add(pnlBottomGrids, 0, 2);

            SetupBottomTodayBookingsWidget();
            SetupBottomMaintenanceWidget();
            BuildInteractiveRoomMatrix();
        }

        public void SetPollingEnabled(bool enabled)
        {
            if (tmrDateTime == null) return;
            if (enabled) tmrDateTime.Start();
            else tmrDateTime.Stop();
        }

        private Font GetAppFont(float size, FontStyle style = FontStyle.Regular)
        {
            return UITheme.GetFont(size, style);
        }

        private void SetupAppFont(Control parent)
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
                else if (c is DataGridView dgv)
                {
                    dgv.ColumnHeadersDefaultCellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                    dgv.DefaultCellStyle.Font = GetAppFont(9.5f);
                }
                if (c.HasChildren)
                {
                    SetupAppFont(c);
                }
            }
        }

        private Panel CreateKpiCard(string title, string value, Color accentColor, EventHandler clickEvent, Color? pastelBg = null)
        {
            bool isHovered = false;
            Color cardFill = pastelBg ?? UITheme.CardBg;
            bool isTurquoise = pastelBg.HasValue && pastelBg.Value == UITheme.Turquoise;
            Color titleColor = isTurquoise ? UITheme.TextDark : UITheme.TextDark;
            Color valColor = isTurquoise ? Color.FromArgb(15, 23, 42) : UITheme.TextDark;
            Color iconColor = isTurquoise ? Color.White : accentColor;

            DoubleBufferedPanel card = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(220, 76),
                Margin = new Padding(6, 2, 6, 4),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };

            // Extract trailing emoji icon if present for clean badge rendering
            string iconEmoji = "📊";
            string cleanTitle = title;
            int lastSpace = title.LastIndexOf(' ');
            if (lastSpace > 0 && lastSpace < title.Length - 1)
            {
                string tail = title.Substring(lastSpace + 1).Trim();
                if (tail.Length <= 4 && !char.IsLetterOrDigit(tail[0]))
                {
                    iconEmoji = tail;
                    cleanTitle = title.Substring(0, lastSpace).Trim();
                }
            }

            card.Paint += (s, e) =>
            {
                if (pastelBg.HasValue)
                    UITheme.DrawPastelCard(e.Graphics, card.ClientRectangle, cardFill, 20, isHovered);
                else
                    UITheme.DrawAccentCard(e.Graphics, card.ClientRectangle, CCardBg, accentColor, 18, isHovered, false, topAccent: true);

                // Clean icon badge on the left
                int badgeSize = 42;
                var badgeRect = new Rectangle(16, (card.Height - badgeSize) / 2 + 2, badgeSize, badgeSize);
                using (var badgeBrush = new SolidBrush(isTurquoise ? Color.FromArgb(45, Color.White) : Color.FromArgb(30, accentColor)))
                {
                    e.Graphics.FillEllipse(badgeBrush, badgeRect);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    iconEmoji,
                    new Font("Segoe UI Emoji", 14f),
                    badgeRect,
                    iconColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            Label lblTitle = new Label
            {
                Text = cleanTitle,
                Location = new Point(64, 12),
                Size = new Size(card.Width - 80, 22),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = GetAppFont(10f, FontStyle.Bold),
                ForeColor = titleColor,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.No,
                Cursor = Cursors.Hand
            };

            Label lblVal = new Label
            {
                Text = value,
                Location = new Point(64, 36),
                Size = new Size(card.Width - 80, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Font = GetAppFont(13f, FontStyle.Bold),
                ForeColor = valColor,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent,
                RightToLeft = RightToLeft.No,
                Cursor = Cursors.Hand
            };

            if (title.Contains("إيرادات")) lblRevValue = lblVal;
            else if (title.Contains("مشغولة")) lblOccValue = lblVal;
            else if (title.Contains("حجوزات")) lblBookingsValue = lblVal;
            else if (title.Contains("صيانة")) lblMaintValue = lblVal;

            Action<bool> setHover = (h) =>
            {
                if (isHovered != h)
                {
                    isHovered = h;
                    card.Invalidate();
                }
            };

            foreach (Control c in new Control[] { card, lblTitle, lblVal })
            {
                c.Click += clickEvent;
                c.MouseEnter += (s, e) => setHover(true);
                c.MouseLeave += (s, e) =>
                {
                    if (!card.ClientRectangle.Contains(card.PointToClient(Control.MousePosition)))
                        setHover(false);
                };
            }

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblVal);

            return card;
        }

        private Panel CreateLegendIndicator(string labelText, Color color)
        {
            Panel p = new Panel { Size = new Size(110, 26), BackColor = Color.Transparent };

            Panel bullet = new Panel
            {
                Size = new Size(12, 12),
                Location = new Point(90, 5),
                BackColor = color
            };
            bullet.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, 11, 11);
                    e.Graphics.SetClip(path);
                    e.Graphics.Clear(color);
                }
            };

            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(5, 1),
                Size = new Size(80, 24),
                Font = GetAppFont(9f),
                ForeColor = Color.FromArgb(75, 85, 99),
                TextAlign = ContentAlignment.MiddleLeft,
                RightToLeft = RightToLeft.No
            };

            p.Controls.Add(bullet);
            p.Controls.Add(lbl);
            return p;
        }

        private void SetupBottomTodayBookingsWidget()
        {
            DoubleBufferedPanel card = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(400, 180),
                BackColor = Color.Transparent,
                Margin = new Padding(6, 0, 6, 6),
                Padding = new Padding(15)
            };
            card.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, card.Width, card.Height), Color.White, 18);
            };
            pnlBottomGrids.Controls.Add(card, 0, 0);

            Label lblTitle = new Label
            {
                Text = "📅  حركة الحجوزات المالية المسجلة اليوم",
                Location = new Point(card.Width - 365, 14),
                Size = new Size(350, 28),
                Font = GetAppFont(11f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Controls.Add(lblTitle);

            dgvTodayBookings = new DataGridView
            {
                Location = new Point(16, 48),
                Size = new Size(card.Width - 32, Math.Max(100, card.Height - 66)),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 34 },
                GridColor = Color.FromArgb(240, 240, 240),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            UITheme.StyleDataGridView(dgvTodayBookings, UITheme.TableHeaderBlue);
            dgvTodayBookings.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvTodayBookings.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            card.Controls.Add(dgvTodayBookings);
            card.SizeChanged += (s, e) =>
            {
                dgvTodayBookings.Size = new Size(card.Width - 32, Math.Max(100, card.Height - 66));
                lblTitle.Location = new Point(card.Width - 365, 14);
            };
        }

        private void SetupBottomMaintenanceWidget()
        {
            DoubleBufferedPanel card = new DoubleBufferedPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(400, 180),
                BackColor = Color.Transparent,
                Margin = new Padding(6, 0, 6, 6),
                Padding = new Padding(15)
            };
            card.Paint += (s, e) =>
            {
                BookingsListForm.DrawSmoothCard(e.Graphics, new Rectangle(0, 0, card.Width, card.Height), Color.White, 18);
            };
            pnlBottomGrids.Controls.Add(card, 1, 0);

            Label lblTitle = new Label
            {
                Text = "🔧  بلاغات وأعطال الصيانة الفنية النشطة",
                Location = new Point(card.Width - 295, 14),
                Size = new Size(280, 28),
                Font = GetAppFont(11f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Controls.Add(lblTitle);

            Button btnAddMaint = new Button
            {
                Text = "➕  بلاغ جديد",
                Size = new Size(95, 28),
                Location = new Point(16, 12),
                BackColor = CDanger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddMaint.FlatAppearance.BorderSize = 0;
            btnAddMaint.Click += btnAddMaint_Click;
            card.Controls.Add(btnAddMaint);

            dgvActiveMaint = new DataGridView
            {
                Location = new Point(16, 48),
                Size = new Size(card.Width - 32, Math.Max(100, card.Height - 66)),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                EnableHeadersVisualStyles = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 34 },
                GridColor = Color.FromArgb(240, 240, 240),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            UITheme.StyleDataGridView(dgvActiveMaint, UITheme.PrimaryTeal);
            dgvActiveMaint.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvActiveMaint.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            card.Controls.Add(dgvActiveMaint);

            // Wire priority coloring on CellFormatting
            dgvActiveMaint.CellFormatting += dgvActiveMaint_CellFormatting;

            card.SizeChanged += (s, e) =>
            {
                dgvActiveMaint.Size = new Size(card.Width - 32, Math.Max(100, card.Height - 66));
                btnAddMaint.Location = new Point(16, 12);
                lblTitle.Location = new Point(card.Width - 295, 14);
            };
        }

        private void dgvActiveMaint_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvActiveMaint.Columns[e.ColumnIndex].Name == "Priority" && e.Value != null)
            {
                string val = e.Value.ToString();
                if (val == "عاجل" || val == "حرج")
                {
                    e.CellStyle.ForeColor = CDanger;
                    e.CellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                }
                else if (val == "عالي" || val == "متوسط")
                {
                    e.CellStyle.ForeColor = CWarning;
                    e.CellStyle.Font = GetAppFont(9.5f, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle.ForeColor = CSuccess;
                }
            }
        }

        // ==================================================================
        //  DATABASE DATA LOADERS (Asynchronous)
        // ==================================================================
        private async System.Threading.Tasks.Task LoadLiveStatisticsAsync()
        {
            if (_isLoadingStats) return;
            _isLoadingStats = true;
            try
            {
                DateTime today = DateTime.Today;

                var stats = await System.Threading.Tasks.Task.Run(() =>
                {
                    decimal revToday = 0;
                    int occupiedCount = 0;
                    int totalRooms = 72;
                    int checkIns = 0;
                    int checkOuts = 0;
                    int activeMaint = 0;
                    DataTable dtView = new DataTable();
                    dtView.Columns.Add("BookingRef", typeof(string));
                    dtView.Columns.Add("GuestName", typeof(string));
                    dtView.Columns.Add("TotalAmount", typeof(string));
                    dtView.Columns.Add("CreatedAt", typeof(string));
                    DataTable dtMaint = new DataTable();
                    DataTable dtRooms = new DataTable();

                    try
                    {
                        using (var conn = new System.Data.SqlClient.SqlConnection(DatabaseHelper.ConnectionString))
                        {
                            conn.Open();
                            // Single batched query returning 4 result sets (eliminates 10+ roundtrips & N+1 loop)
                            string batchSql = @"
                                SELECT
                                    ISNULL((SELECT SUM(TotalAmount) FROM Bookings WHERE CAST(BookingTimestamp AS DATE) = @today), 0) AS RevToday,
                                    (SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied') AS OccupiedCount,
                                    (SELECT COUNT(*) FROM Rooms) AS TotalRooms,
                                    (SELECT COUNT(*) FROM Bookings WHERE CAST(ActualCheckIn AS DATE) = @today) AS CheckIns,
                                    (SELECT COUNT(*) FROM Bookings WHERE CAST(ActualCheckOut AS DATE) = @today) AS CheckOuts,
                                    (SELECT COUNT(*) FROM MaintenanceRequests WHERE Status NOT LIKE N'%مكتمل%' AND Status NOT LIKE N'%مصلح%') AS ActiveMaint;

                                SELECT b.BookingRef, b.TotalAmount, b.BookingTimestamp AS CreatedAt,
                                       ISNULL(g.FullName, N'نزيل رئيسي') AS GuestName
                                FROM Bookings b
                                OUTER APPLY (
                                    SELECT TOP 1 bg.FullName
                                    FROM BookingGuests bg
                                    WHERE bg.BookingRef = b.BookingRef AND bg.Relation = 'None'
                                ) g
                                WHERE CAST(b.BookingTimestamp AS DATE) = @today
                                ORDER BY b.BookingTimestamp DESC;

                                SELECT RoomNumber, IssueType, Priority, AssignedTo, Status
                                FROM MaintenanceRequests
                                WHERE Status NOT LIKE N'%مكتمل%' AND Status NOT LIKE N'%مصلح%'
                                ORDER BY CASE WHEN Priority = N'عاجل' THEN 1 WHEN Priority = N'عالي' THEN 2 WHEN Priority = N'متوسط' THEN 3 ELSE 4 END, RequestTimestamp DESC;

                                SELECT RoomNumber, Status FROM Rooms;";

                            using (var cmd = new System.Data.SqlClient.SqlCommand(batchSql, conn))
                            {
                                cmd.CommandTimeout = 30;
                                cmd.Parameters.AddWithValue("@today", today);
                                using (var da = new System.Data.SqlClient.SqlDataAdapter(cmd))
                                using (var ds = new DataSet())
                                {
                                    da.Fill(ds);
                                    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                    {
                                        var r0 = ds.Tables[0].Rows[0];
                                        revToday = Convert.ToDecimal(r0["RevToday"]);
                                        occupiedCount = Convert.ToInt32(r0["OccupiedCount"]);
                                        int tRooms = Convert.ToInt32(r0["TotalRooms"]);
                                        if (tRooms > 0) totalRooms = tRooms;
                                        checkIns = Convert.ToInt32(r0["CheckIns"]);
                                        checkOuts = Convert.ToInt32(r0["CheckOuts"]);
                                        activeMaint = Convert.ToInt32(r0["ActiveMaint"]);
                                    }
                                    if (ds.Tables.Count > 1)
                                    {
                                        foreach (DataRow r in ds.Tables[1].Rows)
                                        {
                                            string bRef = r["BookingRef"].ToString();
                                            string guestName = r["GuestName"].ToString();
                                            decimal amt = Convert.ToDecimal(r["TotalAmount"]);
                                            string time = Convert.ToDateTime(r["CreatedAt"]).ToString("HH:mm");
                                            dtView.Rows.Add(bRef, guestName, $"{amt:N2} د.ل", time);
                                        }
                                    }
                                    if (ds.Tables.Count > 2) dtMaint = ds.Tables[2];
                                    if (ds.Tables.Count > 3) dtRooms = ds.Tables[3];
                                }
                            }
                        }
                    }
                    catch { }

                    return new
                    {
                        RevToday = revToday,
                        OccupiedCount = occupiedCount,
                        TotalRooms = totalRooms,
                        CheckIns = checkIns,
                        CheckOuts = checkOuts,
                        ActiveMaint = activeMaint,
                        BookingsTable = dtView,
                        MaintenanceTable = dtMaint,
                        RoomsTable = dtRooms
                    };
                });

                if (this.IsDisposed) return;

                // Update UI components safely
                lblRevValue.Text = $"{stats.RevToday:N2} د.ل";
                lblOccValue.Text = $"{stats.OccupiedCount} / {stats.TotalRooms} غرفة";
                lblBookingsValue.Text = $"دخول: {stats.CheckIns}   |   خروج: {stats.CheckOuts}";
                lblMaintValue.Text = $"{stats.ActiveMaint} بلاغ نشط";

                dgvTodayBookings.DataSource = stats.BookingsTable;
                if (dgvTodayBookings.Columns.Count > 0)
                {
                    dgvTodayBookings.Columns["BookingRef"].HeaderText = "رقم المرجع";
                    dgvTodayBookings.Columns["GuestName"].HeaderText = "النزيل الرئيسي";
                    dgvTodayBookings.Columns["TotalAmount"].HeaderText = "القيمة المسددة";
                    dgvTodayBookings.Columns["CreatedAt"].HeaderText = "ساعة التسجيل";
                }

                dgvActiveMaint.DataSource = stats.MaintenanceTable;
                if (dgvActiveMaint.Columns.Count > 0)
                {
                    dgvActiveMaint.Columns["RoomNumber"].HeaderText = "رقم الغرفة";
                    dgvActiveMaint.Columns["IssueType"].HeaderText = "نوع العطل";
                    dgvActiveMaint.Columns["Priority"].HeaderText = "الأولوية";
                    dgvActiveMaint.Columns["AssignedTo"].HeaderText = "الفني المعين";
                    dgvActiveMaint.Columns["Status"].HeaderText = "حالة البلاغ";
                }

                UpdateRoomMatrixStatusesFromTable(stats.RoomsTable);
            }
            finally
            {
                _isLoadingStats = false;
            }
        }

        private async void LoadLiveStatistics()
        {
            await LoadLiveStatisticsAsync();
        }

        // ══════════════════════════════════════════════════════════════════
        // 🎯 الجسر البرمجي العام والمطلوب لتحديث الشاشة فوراً من الخارج 🎯
        // ══════════════════════════════════════════════════════════════════
        public async void LoadDashboardStats()
        {
            await LoadLiveStatisticsAsync();
            UpdateRoomMatrixStatuses();
        }

        // ==================================================================
        //  INTERACTIVE ROOM MATRIX BUILDER & COLORING
        // ==================================================================
        private Dictionary<int, Button> _roomButtons = new Dictionary<int, Button>();

        private int _lastMatrixWidth = -1;

        private void BuildInteractiveRoomMatrix()
        {
            flpRoomRows.SuspendLayout();
            flpRoomRows.Controls.Clear();
            _roomButtons.Clear();
            _lastRoomStatuses.Clear();

            int panelRowWidth = flpRoomRows.ClientSize.Width > 200 ? flpRoomRows.ClientSize.Width - 16 : 960;
            _lastMatrixWidth = flpRoomRows.ClientSize.Width;

            int labelW = 72;
            int roomsAvailW = panelRowWidth - labelW - 14;
            int stepW = Math.Max(46, roomsAvailW / 12);
            int btnW = Math.Max(40, stepW - 6);

            for (int floor = 6; floor >= 1; floor--)
            {
                Panel pnlFloorRow = new Panel
                {
                    Size = new Size(panelRowWidth, 31),
                    BackColor = Color.Transparent,
                    Margin = new Padding(0, 1, 0, 2)
                };

                Label lblFloor = new Label
                {
                    Text = $"الطابق {floor}",
                    Location = new Point(panelRowWidth - labelW - 4, 2),
                    Size = new Size(labelW, 26),
                    Font = GetAppFont(9f, FontStyle.Bold),
                    ForeColor = UITheme.TextMuted,
                    TextAlign = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.No
                };
                pnlFloorRow.Controls.Add(lblFloor);

                int startX = panelRowWidth - labelW - 10;
                for (int r = 1; r <= 12; r++)
                {
                    int roomNo = (floor * 100) + r;
                    startX -= stepW;

                    Button btnRoom = new Button
                    {
                        Text = roomNo.ToString(),
                        Size = new Size(btnW, 26),
                        Location = new Point(startX, 2),
                        FlatStyle = FlatStyle.Flat,
                        Font = GetAppFont(8.5f, FontStyle.Bold),
                        ForeColor = Color.White,
                        BackColor = CInfo,
                        Cursor = Cursors.Hand,
                        Tag = roomNo
                    };
                    btnRoom.FlatAppearance.BorderSize = 0;
                    UITheme.ApplyRoundedCorners(btnRoom, 7);
                    btnRoom.Click += btnRoom_Click;

                    _roomButtons[roomNo] = btnRoom;
                    pnlFloorRow.Controls.Add(btnRoom);
                }

                flpRoomRows.Controls.Add(pnlFloorRow);
            }
            flpRoomRows.ResumeLayout(true);

            flpRoomRows.SizeChanged -= FlpRoomRows_SizeChanged;
            flpRoomRows.SizeChanged += FlpRoomRows_SizeChanged;
        }

        private void FlpRoomRows_SizeChanged(object sender, EventArgs e)
        {
            if (Math.Abs(flpRoomRows.ClientSize.Width - _lastMatrixWidth) > 24 && flpRoomRows.ClientSize.Width > 300)
            {
                BuildInteractiveRoomMatrix();
                UpdateRoomMatrixStatuses();
            }
        }

        private void UpdateRoomMatrixStatusesFromTable(DataTable dtRooms)
        {
            if (dtRooms == null) return;
            try
            {
                foreach (DataRow r in dtRooms.Rows)
                {
                    int rNum = Convert.ToInt32(r["RoomNumber"]);
                    string status = r["Status"].ToString();

                    if (_roomButtons.ContainsKey(rNum))
                    {
                        if (_lastRoomStatuses.TryGetValue(rNum, out string prevStatus) && prevStatus == status)
                        {
                            continue;
                        }
                        _lastRoomStatuses[rNum] = status;

                        Button btn = _roomButtons[rNum];
                        if (status == "Available")
                        {
                            btn.BackColor = CInfo;
                        }
                        else if (status == "Occupied")
                        {
                            btn.BackColor = CSuccess;
                        }
                        else if (status == "NeedsCleaning")
                        {
                            btn.BackColor = CWarning;
                        }
                        else
                        {
                            btn.BackColor = CDanger;
                        }

                        _roomToolTip.SetToolTip(btn, $"غرفة رقم {rNum}  •  الحالة: {GetRoomStatusArabic(status)}");
                    }
                }
            }
            catch { }
        }

        private void UpdateRoomMatrixStatuses()
        {
            try
            {
                DataTable dtRooms = DatabaseHelper.ExecuteQuery("SELECT RoomNumber, Status FROM Rooms");
                UpdateRoomMatrixStatusesFromTable(dtRooms);
            }
            catch { }
        }

        public static string GetRoomStatusArabic(string status)
        {
            if (status == null) return null;

            switch (status.Trim().ToLower(System.Globalization.CultureInfo.InvariantCulture))
            {
                case "available": return "متاحة للنزلاء";
                case "occupied": return "مشغولة حالياً";
                case "needscleaning": return "تتطلب تنظيف فوري";
                case "maintenance": return "تحت الصيانة الطارئة";
                case "outoforder": return "خارج الخدمة (مغلقة)";
                case "booked": return "محجوزة";
                default: return status;
            }
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int rNum)
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT RoomType, PricePerNight, Status FROM Rooms WHERE RoomNumber = @r",
                    new Dictionary<string, object> { { "@r", rNum } }
                );

                if (dt.Rows.Count == 0) return;

                string type = dt.Rows[0]["RoomType"].ToString();
                decimal price = Convert.ToDecimal(dt.Rows[0]["PricePerNight"]);
                string status = dt.Rows[0]["Status"].ToString();

                string arType = RoomsControl.GetRoomTypeArabic(type);

                string message = $"🏨  تفاصيل الغرفة رقم: {rNum}\n" +
                                 $"← الصنف: {arType}\n" +
                                 $"← السعر لليلة: {price:N2} د.ل\n" +
                                 $"← الحالة الحالية: {GetRoomStatusArabic(status)}\n\n";

                if (status == "Occupied")
                {
                    try
                    {
                        DataTable dtGuest = DatabaseHelper.ExecuteQuery(
                            "SELECT bg.FullName, bg.PhoneNumber, bg.Gender, bg.BookingRef, b.CheckIn, b.CheckOut " +
                            "FROM BookingGuests bg " +
                            "JOIN Bookings b ON bg.BookingRef = b.BookingRef " +
                            "WHERE bg.RoomNumber = @room AND b.Status = N'قيد الإقامة'",
                            new Dictionary<string, object> { { "@room", rNum } }
                        );

                        if (dtGuest.Rows.Count > 0)
                        {
                            string name = dtGuest.Rows[0]["FullName"].ToString();
                            string phone = dtGuest.Rows[0]["PhoneNumber"]?.ToString() ?? "لا يوجد";
                            string checkInStr = Convert.ToDateTime(dtGuest.Rows[0]["CheckIn"]).ToString("yyyy-MM-dd");
                            string checkOutStr = Convert.ToDateTime(dtGuest.Rows[0]["CheckOut"]).ToString("yyyy-MM-dd");
                            string bRef = dtGuest.Rows[0]["BookingRef"].ToString();

                            message += $"👤  بيانات مقيم الغرفة الحالي:\n" +
                                       $"  • الاسم: {name}\n" +
                                       $"  • هاتف: {phone}\n" +
                                       $"  • رقم مرجع الحجز: {bRef}\n" +
                                       $"  • الدخول: {checkInStr}\n" +
                                       $"  • المغادرة المقدرة: {checkOutStr}";
                        }
                        else
                        {
                            message += "👤  النزيل المقيم: (لم تكتمل المزامنة الفندقية للإقامة).";
                        }
                    }
                    catch { }
                }
                else if (status == "Maintenance" || status == "OutOfOrder")
                {
                    try
                    {
                        DataTable dtM = DatabaseHelper.ExecuteQuery(
                            "SELECT TOP 1 IssueType, Description, Priority, AssignedTo FROM MaintenanceRequests WHERE RoomNumber = @room AND Status != N'مكتمل' ORDER BY RequestTimestamp DESC",
                            new Dictionary<string, object> { { "@room", rNum } }
                        );

                        if (dtM.Rows.Count > 0)
                        {
                            message += $"🔧  عطل الصيانة النشط:\n" +
                                       $"  • العطل: {dtM.Rows[0]["IssueType"]}\n" +
                                       $"  • الوصف: {dtM.Rows[0]["Description"]}\n" +
                                       $"  • الأولوية: {dtM.Rows[0]["Priority"]}\n" +
                                       $"  • الفني المعالج: {dtM.Rows[0]["AssignedTo"]}";
                        }
                    }
                    catch { }
                }

                MessageBox.Show(message, $"تفاصيل الغرفة {rNum}", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        private void btnNotifications_Click(object sender, EventArgs e)
        {
            Point screenPos = btnNotifications.PointToScreen(new Point(0, btnNotifications.Height));
            NotificationsPopupForm popup = new NotificationsPopupForm(screenPos);
            popup.Show();
        }

        private void pnlProfile_Click(object sender, EventArgs e)
        {
            Point screenPos = pnlProfile.PointToScreen(new Point(0, pnlProfile.Height));
            ProfilePopupForm popup = new ProfilePopupForm(screenPos, () =>
            {
                var res = MessageBox.Show("هل أنت متأكد من رغبتك في تسجيل الخروج والرجوع لشاشة الدخول؟", "تسجيل خروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                if (res == DialogResult.Yes)
                {
                    Application.Restart();
                }
            }, () =>
            {
                using (var changeDlg = new ChangePasswordForm())
                {
                    changeDlg.ShowDialog();
                }
            });
            popup.Show();
        }

        private void cardRevenue_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            decimal totalRevenue = 0;

            try
            {
                object val = DatabaseHelper.ExecuteScalar(
                    "SELECT SUM(TotalAmount) FROM Bookings WHERE CAST(BookingTimestamp AS DATE) = @today",
                    new Dictionary<string, object> { { "@today", today } }
                );
                if (val != null && val != DBNull.Value) totalRevenue = Convert.ToDecimal(val);
            }
            catch { }

            string summary = $"💵  تفاصيل الإيرادات المحصلة اليوم:\n" +
                             $"---------------------------------\n" +
                             $"إجمالي الدخل اليومي المحصل: {totalRevenue:N2} د.ل";

            using (var kpiPopup = new KpiDetailsPopupForm("مخلص الإيرادات المحصلة اليوم", summary, true))
            {
                if (kpiPopup.ShowDialog() == DialogResult.OK)
                {
                    using (var reportsFrm = new StatisticalReportsForm())
                    {
                        reportsFrm.ShowDialog();
                    }
                }
            }
        }

        private void cardOccupied_Click(object sender, EventArgs e)
        {
            int available = 0, occupied = 0, cleaning = 0, maint = 0;
            try
            {
                available = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'"));
                occupied = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied'"));
                cleaning = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status = 'NeedsCleaning'"));
                maint = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status = 'Maintenance' OR Status = 'OutOfOrder'"));
            }
            catch { }

            int total = available + occupied + cleaning + maint;
            double occRate = total > 0 ? (double)occupied / total * 100 : 0;

            string summary = $"🛏️  ملخص غرف فندق السرايا (العدد الكلي: {total}):\n" +
                             $"---------------------------------------\n" +
                             $"• غرف مشغولة بالنزلاء: {occupied} غرفة ({occRate:F1}%)\n" +
                             $"• غرف شاغرة جاهزة: {available} غرفة\n" +
                             $"• غرف تحت التنظيف الدوري: {cleaning} غرفة\n" +
                             $"• غرف مغلقة صيانة/أعطال: {maint} غرفة";

            using (var kpiPopup = new KpiDetailsPopupForm("إحصاء الإشغال والجاهزية الفندقية", summary, false))
            {
                kpiPopup.ShowDialog();
            }
        }

        private void cardBookings_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;
            string listIn = "";
            string listOut = "";

            try
            {
                DataTable dtIn = DatabaseHelper.ExecuteQuery(
                    "SELECT TOP 5 b.BookingRef, bg.FullName FROM Bookings b " +
                    "JOIN BookingGuests bg ON b.BookingRef = bg.BookingRef AND bg.Relation = 'None' " +
                    "WHERE CAST(b.CheckIn AS DATE) = @today",
                    new Dictionary<string, object> { { "@today", today } }
                );
                foreach (DataRow r in dtIn.Rows)
                {
                    listIn += $"  - حجز {r["BookingRef"]} للنزيل: {r["FullName"]}\n";
                }

                DataTable dtOut = DatabaseHelper.ExecuteQuery(
                    "SELECT TOP 5 b.BookingRef, bg.FullName FROM Bookings b " +
                    "JOIN BookingGuests bg ON b.BookingRef = bg.BookingRef AND bg.Relation = 'None' " +
                    "WHERE CAST(b.CheckOut AS DATE) = @today",
                    new Dictionary<string, object> { { "@today", today } }
                );
                foreach (DataRow r in dtOut.Rows)
                {
                    listOut += $"  - حجز {r["BookingRef"]} للمغادرة: {r["FullName"]}\n";
                }
            }
            catch { }

            if (string.IsNullOrEmpty(listIn)) listIn = "  (لا يوجد قادمون مسجلون اليوم)\n";
            if (string.IsNullOrEmpty(listOut)) listOut = "  (لا يوجد مغادرون مسجلون اليوم)\n";

            string summary = $"📅  حركة النزلاء السكنية لليوم:\n" +
                             $"----------------------------------\n" +
                             $"📥 النزلاء القادمون اليوم لتسجيل الدخول:\n{listIn}\n" +
                             $"📤 النزلاء المغادرون اليوم لتسجيل الخروج:\n{listOut}";

            using (var kpiPopup = new KpiDetailsPopupForm("ملخص حجوزات وحركة اليوم", summary, false, "➕  تسجيل حجز فندقي جديد"))
            {
                if (kpiPopup.ShowDialog() == DialogResult.OK)
                {
                    using (var wiz = new BookingWizardForm())
                    {
                        if (wiz.ShowDialog() == DialogResult.OK)
                        {
                            LoadLiveStatistics();
                        }
                    }
                }
            }
        }

        private void cardMaintenance_Click(object sender, EventArgs e)
        {
            string listCritical = "";
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT TOP 5 RoomNumber, IssueType, Priority FROM MaintenanceRequests " +
                    "WHERE Status != N'مكتمل' AND Status != N'مكتملة' " +
                    "ORDER BY CASE WHEN Priority = N'عاجل' THEN 1 WHEN Priority = N'عالي' THEN 2 ELSE 3 END, RequestTimestamp DESC"
                );
                foreach (DataRow r in dt.Rows)
                {
                    listCritical += $"  - الغرفة {r["RoomNumber"]} ({r["IssueType"]}) أولوية: {r["Priority"]}\n";
                }
            }
            catch { }

            if (string.IsNullOrEmpty(listCritical)) listCritical = "  (لا توجد بلاغات صيانة نشطة حالياً، الفندق آمن!)\n";

            string summary = $"🔧  بلاغات الصيانة والأعطال النشطة حالياً:\n" +
                             $"---------------------------------------\n" +
                             $"{listCritical}";

            using (var kpiPopup = new KpiDetailsPopupForm("قائمة بلاغات الصيانة النشطة", summary, false, "🛠️  إنشاء بلاغ صيانة فني"))
            {
                if (kpiPopup.ShowDialog() == DialogResult.OK)
                {
                    using (var addM = new AddRequestForm(new HotelManager()))
                    {
                        if (addM.ShowDialog() == DialogResult.OK)
                        {
                            LoadLiveStatistics();
                        }
                    }
                }
            }
        }

        private void btnAddMaint_Click(object sender, EventArgs e)
        {
            using (var addM = new AddRequestForm(new HotelManager()))
            {
                if (addM.ShowDialog() == DialogResult.OK)
                {
                    LoadLiveStatistics();
                }
            }
        }

        private void btnFinancialReport_Click(object sender, EventArgs e)
        {
            using (var reportFrm = new FinancialReportForm())
            {
                reportFrm.ShowDialog();
            }
        }
    }

    // ==================================================================
    //  POPUP FORM: Notifications Dropdown (Bell icon)
    // ==================================================================
    public class NotificationsPopupForm : Form
    {
        public NotificationsPopupForm(Point screenPos)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(320, 260);
            this.StartPosition = FormStartPosition.Manual;
            this.Location = screenPos;
            this.BackColor = Color.White;
            this.ShowInTaskbar = false;
            this.RightToLeft = RightToLeft.Yes;

            this.Deactivate += (s, e) => this.Close();

            this.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryTeal, 2f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            Label lblHeader = new Label
            {
                Text = "🔔  الإشعارات الطارئة النشطة",
                Location = new Point(15, 12),
                Size = new Size(290, 24),
                Font = UITheme.GetFont(10f, FontStyle.Bold),
                ForeColor = UITheme.PrimaryTeal
            };
            this.Controls.Add(lblHeader);

            Panel line = new Panel { Size = new Size(290, 1), Location = new Point(15, 42), BackColor = Color.FromArgb(226, 232, 240) };
            this.Controls.Add(line);

            FlowLayoutPanel flp = new FlowLayoutPanel
            {
                Location = new Point(10, 48),
                Size = new Size(300, 200),
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = Color.Transparent
            };
            this.Controls.Add(flp);

            int maintCount = 0;
            int cleaningCount = 0;
            int guestCheckInCount = 0;
            try
            {
                maintCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM MaintenanceRequests WHERE Status != N'مكتمل' AND Priority = N'عاجل'"));
                cleaningCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Rooms WHERE Status = 'NeedsCleaning'"));
                guestCheckInCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM Bookings WHERE CAST(BookingTimestamp AS DATE) = CAST(GETDATE() AS DATE)"));
            }
            catch { }

            AddNotificationItem(flp, $"🚨  يوجد {maintCount} بلاغ صيانة حرج يتطلب التعين فورا!", UITheme.Danger, UITheme.PastelPeach);
            AddNotificationItem(flp, $"🧹  يوجد {cleaningCount} غرف شاغرة غير جاهزة تتطلب تنظيف دوري.", UITheme.Warning, UITheme.SoftTintBg);
            AddNotificationItem(flp, $"✨  تم تسجيل {guestCheckInCount} حجز نزلاء سكنية جديدة اليوم.", UITheme.Success, UITheme.PastelMint);
            AddNotificationItem(flp, "💡  تلميح: تأكد من تفعيل الصيانة الوقائية للفندق أسبوعياً.", UITheme.TextMuted, UITheme.SoftTintBg);
            UITheme.ApplyFont(this);
        }

        private void AddNotificationItem(FlowLayoutPanel panel, string txt, Color color, Color? bgTint = null)
        {
            Label lbl = new Label
            {
                Text = txt,
                Size = new Size(275, 42),
                Font = UITheme.GetFont(9f),
                ForeColor = UITheme.TextDark,
                BackColor = bgTint ?? UITheme.SoftTintBg,
                Margin = new Padding(0, 4, 0, 4),
                Padding = new Padding(8, 4, 12, 4),
                TextAlign = ContentAlignment.MiddleRight
            };
            lbl.Paint += (s, e) =>
            {
                using (var br = new SolidBrush(color))
                {
                    e.Graphics.FillRectangle(br, lbl.Width - 4, 0, 4, lbl.Height);
                }
            };
            panel.Controls.Add(lbl);
        }
    }

    // ==================================================================
    //  POPUP FORM: Profile Actions Dropdown
    // ==================================================================
    public class ProfilePopupForm : Form
    {
        public ProfilePopupForm(Point screenPos, Action onLogout, Action onChangePassword)
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Size = new Size(220, 175);
            this.StartPosition = FormStartPosition.Manual;
            this.Location = screenPos;
            this.BackColor = Color.White;
            this.ShowInTaskbar = false;
            this.RightToLeft = RightToLeft.Yes;

            this.Deactivate += (s, e) => this.Close();

            this.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240), 2f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, this.Width - 1, this.Height - 1);
                }
            };

            Label lblUser = new Label
            {
                Text = $"👤  {UserSession.FullName}",
                Location = new Point(15, 15),
                Size = new Size(190, 22),
                Font = new Font("Cairo", 10f, FontStyle.Bold),
                ForeColor = Color.Black
            };
            Label lblRole = new Label
            {
                Text = $"🔑  الرتبة: {GetRoleArabicName(UserSession.Role)}",
                Location = new Point(15, 38),
                Size = new Size(190, 20),
                Font = new Font("Cairo", 9f),
                ForeColor = Color.DimGray
            };
            this.Controls.Add(lblUser);
            this.Controls.Add(lblRole);

            Panel line = new Panel { Size = new Size(190, 1), Location = new Point(15, 62), BackColor = Color.FromArgb(240, 240, 240) };
            this.Controls.Add(line);

            Button btnPass = new Button
            {
                Text = "🔑  تغيير كلمة المرور",
                Size = new Size(190, 36),
                Location = new Point(15, 75),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(75, 85, 99),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Cairo", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnPass.FlatAppearance.BorderSize = 0;
            btnPass.Click += (s, e) => { this.Close(); onChangePassword?.Invoke(); };
            this.Controls.Add(btnPass);

            Button btnLogout = new Button
            {
                Text = "🚪  تسجيل الخروج",
                Size = new Size(190, 36),
                Location = new Point(15, 120),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(254, 242, 242),
                ForeColor = Color.FromArgb(220, 38, 38),
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Cairo", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { this.Close(); onLogout?.Invoke(); };
            this.Controls.Add(btnLogout);
            UITheme.ApplyFont(this);
        }

        private string GetRoleArabicName(string role)
        {
            if (role == "Admin") return "المدير العام للنظام";
            if (role == "Receptionist") return "موظف الاستقبال فندقياً";
            if (role == "Maintenance") return "مشرف الصيانة الفنية";
            return role;
        }
    }

    // ==================================================================
    //  DIALOG FORM: Change Password
    // ==================================================================
    public class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            this.Size = new Size(350, 280);
            this.Text = "تغيير كلمة المرور السرية";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;

            Label lblOld = new Label { Text = "كلمة المرور الحالية", Location = new Point(20, 20), Size = new Size(295, 20), Font = UITheme.GetFont(9.5f, FontStyle.Bold), ForeColor = UITheme.TextDark };
            TextBox txtOld = new TextBox { Location = new Point(20, 45), Size = new Size(295, 30), UseSystemPasswordChar = true, Font = UITheme.GetFont(10f) };

            Label lblNew = new Label { Text = "كلمة المرور الجديدة", Location = new Point(20, 85), Size = new Size(295, 20), Font = UITheme.GetFont(9.5f, FontStyle.Bold), ForeColor = UITheme.TextDark };
            TextBox txtNew = new TextBox { Location = new Point(20, 110), Size = new Size(295, 30), UseSystemPasswordChar = true, Font = UITheme.GetFont(10f) };

            Button btnSave = new Button { Text = "💾  حفظ التحديث", Size = new Size(135, 38), Location = new Point(180, 175), BackColor = UITheme.PrimaryTeal, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = UITheme.GetFont(9.5f, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += (s, e) =>
            {
                string oldP = txtOld.Text.Trim();
                string newP = txtNew.Text.Trim();

                if (string.IsNullOrEmpty(oldP) || string.IsNullOrEmpty(newP))
                {
                    MessageBox.Show("من فضلك أدخل كلمة المرور الحالية والجديدة أولاً.", "تنبيه إدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    object count = DatabaseHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM Users WHERE Username = @u AND Password = @p",
                        new Dictionary<string, object> { { "@u", UserSession.Username }, { "@p", oldP } }
                    );

                    if (Convert.ToInt32(count) == 0)
                    {
                        MessageBox.Show("كلمة المرور الحالية المدخلة خاطئة وغير مطابقة للنظام!", "خطأ التحقق", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    DatabaseHelper.ExecuteNonQuery(
                        "UPDATE Users SET Password = @newP WHERE Username = @u",
                        new Dictionary<string, object> { { "@newP", newP }, { "@u", UserSession.Username } }
                    );

                    MessageBox.Show("تم تحديث كلمة المرور السرية بنجاح فندقياً!", "تحديث ناجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطأ برمي أثناء تحديث كلمة المرور" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            Button btnCancel = new Button { Text = "إلغاء الأمر", Size = new Size(135, 38), Location = new Point(25, 175), BackColor = Color.FromArgb(226, 232, 240), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Cairo", 9.5f, FontStyle.Bold) };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblOld, txtOld, lblNew, txtNew, btnSave, btnCancel });
            UITheme.ApplyFont(this);
        }
    }

    // ==================================================================
    //  DIALOG FORM: KPI Details Popup on click
    // ==================================================================
    public class KpiDetailsPopupForm : Form
    {
        public KpiDetailsPopupForm(string title, string textDetails, bool showRedirectBtn, string redirectBtnText = "عرض التقرير المفصل")
        {
            this.Size = new Size(420, 310);
            this.Text = title;
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.White;
            this.RightToLeft = RightToLeft.Yes;

            this.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryTeal, 3f))
                {
                    e.Graphics.DrawRectangle(pen, 8, 8, this.ClientSize.Width - 16, this.ClientSize.Height - 16);
                }
            };

            Label lblDetails = new Label
            {
                Text = textDetails,
                Location = new Point(25, 25),
                Size = new Size(370, 165),
                Font = UITheme.GetFont(10.5f, FontStyle.Regular),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            this.Controls.Add(lblDetails);

            if (showRedirectBtn || !string.IsNullOrEmpty(redirectBtnText))
            {
                Button btnAction = new Button
                {
                    Text = redirectBtnText,
                    Size = new Size(170, 38),
                    Location = new Point(215, 210),
                    BackColor = UITheme.PrimaryTeal,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnAction.FlatAppearance.BorderSize = 0;
                btnAction.Click += (s, e) => { this.DialogResult = DialogResult.OK; this.Close(); };
                this.Controls.Add(btnAction);

                Button btnClose = new Button
                {
                    Text = "إغلاق النافذة",
                    Size = new Size(160, 38),
                    Location = new Point(35, 210),
                    BackColor = UITheme.CardBorder,
                    ForeColor = UITheme.TextDark,
                    FlatStyle = FlatStyle.Flat,
                    Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
                this.Controls.Add(btnClose);
            }
            else
            {
                Button btnClose = new Button
                {
                    Text = "إغلاق النافذة",
                    Size = new Size(200, 38),
                    Location = new Point(110, 210),
                    BackColor = UITheme.PrimaryTeal,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnClose.FlatAppearance.BorderSize = 0;
                btnClose.Click += (s, e) => this.Close();
                this.Controls.Add(btnClose);
            }
            UITheme.ApplyFont(this);
        }
    }
}