using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    /// <summary>
    /// شاشة إدارة الغرف - تعرض الكروت الإحصائية وشبكة الغرف
    /// </summary>
    public partial class RoomsControl : UserControl
    {
        // ─── مرجع مدير الفندق ──────────────────────────────────────────────
        private readonly HotelManager _manager;

        // ─── عناصر واجهة الكروت الإحصائية ────────────────────────────────

        // فلتر الحالة الحالي (null = عرض الكل)
        private RoomStatus? _activeFilter = null;

        // ─── ألوان حالات الغرف ────────────────────────────────────────────
        public static readonly Color ColorAvailable   = UITheme.PastelMint;     // أخضر نعناعي هادئ - متاح
        public static readonly Color ColorOccupied    = UITheme.PastelBlue;     // أزرق سماوي ناعم - مشغول
        public static readonly Color ColorMaintenance = UITheme.SoftTintBg;     // رمادي دافئ باهت - تحت الصيانة
        public static readonly Color ColorCleaning    = UITheme.PastelPeach;    // برتقالي كريمي باهت - تحتاج تنظيف
        public static readonly Color ColorOutOfOrder  = Color.FromArgb(254, 226, 226);   // أحمر باستيل هادئ - خارج الخدمة OOO

        private readonly ToolTip _toolTip = new ToolTip();

        public RoomsControl() : this(new HotelManager())
        {
        }

        // ─── المُنشئ ────────────────────────────────────────────────────────
        public RoomsControl(HotelManager manager)
        {
            _manager = manager;
            Dock     = DockStyle.Fill;
            BackColor = UITheme.PageBg;
            UITheme.EnableDoubleBuffer(this);
            InitializeComponent();
            SetupRuntimeUI();
            UITheme.EnableDoubleBuffer(_roomsFlow);
            UITheme.ApplyFont(this);
        }

        private void SetupRuntimeUI()
        {
            _titlePanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.PrimaryDark))
                {
                    e.Graphics.DrawLine(pen, 0, _titlePanel.Height - 1, _titlePanel.Width, _titlePanel.Height - 1);
                }
            };

            _cardAvailable   = new StatCard("متاحة",     "✓", ColorAvailable);
            _cardOccupied    = new StatCard("محجوزة",    "👤", ColorOccupied);
            _cardMaintenance = new StatCard("صيانة",     "🔧", ColorMaintenance);
            _cardCleaning    = new StatCard("تنظيف",     "🧹", ColorCleaning);

            _cardAvailable.CardClicked   += () => ApplyFilter(RoomStatus.Available);
            _cardOccupied.CardClicked    += () => ApplyFilter(RoomStatus.Occupied);
            _cardMaintenance.CardClicked += () => ApplyFilter(RoomStatus.Maintenance);
            _cardCleaning.CardClicked    += () => ApplyFilter(RoomStatus.NeedsCleaning);

            _statsPanel.Controls.Add(_cardAvailable);
            _statsPanel.Controls.Add(_cardOccupied);
            _statsPanel.Controls.Add(_cardMaintenance);
            _statsPanel.Controls.Add(_cardCleaning);
            _statsPanel.Resize += (s, e) => LayoutStatCards();

            var showAllBtn = CreateToolbarButton("عرض الكل", 16);
            showAllBtn.Click += (s, e) =>
            {
                _activeFilter = null;
                _cardAvailable.SetActive(false);
                _cardOccupied.SetActive(false);
                _cardMaintenance.SetActive(false);
                _cardCleaning.SetActive(false);
                RefreshRooms();
            };
            _toolbarPanel.Controls.Add(showAllBtn);
            LayoutStatCards();
        }

        private Button CreateToolbarButton(string text, int x)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, 4),
                Size      = new Size(130, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = UITheme.PrimaryTeal,
                ForeColor = Color.White,
                Font      = UITheme.GetFont(10f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                RightToLeft = RightToLeft.Yes
            };
            btn.FlatAppearance.BorderSize  = 0;
            btn.FlatAppearance.MouseOverBackColor = UITheme.PrimaryDark;
            UITheme.ApplyRoundedCorners(btn, 8);
            return btn;
        }

        // ══════════════════════════════════════════════════════════════════
        //  تحديث البيانات
        // ══════════════════════════════════════════════════════════════════
        public async void RefreshAll()
        {
            await RefreshAllAsync();
        }

        public async System.Threading.Tasks.Task RefreshAllAsync()
        {
            // Single background operation: 1 GROUP BY query for stats + rooms from cache
            var data = await System.Threading.Tasks.Task.Run(() =>
            {
                _manager.InvalidateCache(); // force fresh data
                var stats = _manager.GetRoomStats();
                var rooms = _manager.Rooms; // uses the freshly-loaded cache
                return new { Stats = stats, Rooms = rooms };
            });

            _cardAvailable.SetCount(data.Stats.Available);
            _cardOccupied.SetCount(data.Stats.Occupied);
            _cardMaintenance.SetCount(data.Stats.Maintenance);
            _cardCleaning.SetCount(data.Stats.Cleaning);

            await RefreshRoomsAsync(data.Rooms);
        }

        private async void RefreshRooms()
        {
            // When called from filter buttons – reload from DB
            var rooms = await System.Threading.Tasks.Task.Run(() =>
                _activeFilter.HasValue
                    ? _manager.GetRoomsByStatus(_activeFilter.Value)
                    : _manager.Rooms);
            await RefreshRoomsAsync(rooms);
        }

        // Accepts a pre-loaded list to avoid extra DB call when called from RefreshAllAsync
        private async System.Threading.Tasks.Task RefreshRoomsAsync(List<Room> roomsList = null)
        {
            // Explicitly dispose of old controls to prevent memory and GDI leaks
            for (int i = _roomsFlow.Controls.Count - 1; i >= 0; i--)
            {
                _roomsFlow.Controls[i].Dispose();
            }
            _roomsFlow.Controls.Clear();
            _roomsFlow.SuspendLayout();

            List<Room> roomsToShow;
            if (roomsList != null)
            {
                // Use already-loaded list (no DB hit)
                roomsToShow = _activeFilter.HasValue
                    ? roomsList.Where(r => r.Status == _activeFilter.Value).ToList()
                    : roomsList;
            }
            else
            {
                roomsToShow = await System.Threading.Tasks.Task.Run(() =>
                    _activeFilter.HasValue
                        ? _manager.GetRoomsByStatus(_activeFilter.Value)
                        : _manager.Rooms);
            }

            // تجميع حسب الطوابق
            var grouped = roomsToShow
                .GroupBy(r => r.Floor)
                .OrderBy(g => g.Key);

            foreach (var floorGroup in grouped)
            {
                // عنوان الطابق - Fixed width of 1100 to prevent scrollbar layout infinite loops
                var floorLabel = new Label
                {
                    Name        = "FloorLabel",
                    Text        = $"  الطابق {floorGroup.Key}",
                    Font        = new Font("Cairo", 11f, FontStyle.Bold),
                    ForeColor   = Color.FromArgb(52, 73, 94),
                    AutoSize    = false,
                    Width       = 1100,
                    Height      = 32,
                    TextAlign   = ContentAlignment.MiddleRight,
                    RightToLeft = RightToLeft.No,
                    BackColor   = Color.Transparent
                };
                floorLabel.Margin = new Padding(4, 10, 4, 2);
                _roomsFlow.SetFlowBreak(floorLabel, true);
                _roomsFlow.Controls.Add(floorLabel);
                _roomsFlow.SetFlowBreak(floorLabel, true);

                foreach (var room in floorGroup.OrderBy(r => r.RoomNumber))
                {
                    var card = CreateRoomCard(room);
                    _roomsFlow.Controls.Add(card);
                }
            }

            _roomsFlow.ResumeLayout(true);
        }

        // ── بناء كرت الغرفة الفاخر ──────────────────────────────────────────
        private static Color GetStatusAccentColor(RoomStatus status)
        {
            switch (status)
            {
                case RoomStatus.Available:     return UITheme.Success;
                case RoomStatus.Occupied:      return UITheme.Info;
                case RoomStatus.Maintenance:   return Color.FromArgb(100, 116, 139);
                case RoomStatus.NeedsCleaning: return UITheme.Warning;
                case RoomStatus.OutOfOrder:    return UITheme.Danger;
                default:                       return UITheme.TextMuted;
            }
        }

        private Panel CreateRoomCard(Room room)
        {
            Color baseColor = GetStatusColor(room.Status);
            Color accentColor = GetStatusAccentColor(room.Status);
            string statusStr = GetStatusArabic(room.Status);
            bool isHovered = false;

            var card = new DoubleBufferedPanel
            {
                Size      = new Size(138, 112),
                Margin    = new Padding(6),
                BackColor = Color.Transparent,
                Tag       = room.RoomNumber,
                Cursor    = Cursors.Hand
            };

            card.Paint += (s, e) =>
            {
                UITheme.DrawPastelCard(e.Graphics, card.ClientRectangle, baseColor, 16, isHovered);

                // Status pill badge at bottom
                var pillRect = new Rectangle(16, card.Height - 30, card.Width - 32, 20);
                using (var pillPath = UITheme.GetRoundedRectPath(pillRect, 9))
                using (var pillBrush = new SolidBrush(Color.FromArgb(145, Color.White)))
                {
                    e.Graphics.FillPath(pillBrush, pillPath);
                }
                TextRenderer.DrawText(
                    e.Graphics,
                    statusStr,
                    UITheme.GetFont(8f, FontStyle.Bold),
                    pillRect,
                    accentColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            // Label for Room Number
            var lblRoomNo = new Label
            {
                Text      = $"غرفة {room.RoomNumber}",
                Font      = UITheme.GetFont(11f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                Location  = new Point(8, 10),
                Size      = new Size(122, 26),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            // Label for Details (Type + Price)
            string shortType = GetRoomTypeArabic(room.RoomType);
            int parenIdx = shortType.IndexOf('(');
            if (parenIdx > 0) shortType = shortType.Substring(0, parenIdx).Trim();

            var lblDetails = new Label
            {
                Text      = $"{shortType}\n{room.Price:F0} د.ل / ليلة",
                Font      = UITheme.GetFont(8.5f, FontStyle.Regular),
                ForeColor = UITheme.TextMuted,
                Location  = new Point(8, 36),
                Size      = new Size(122, 40),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            card.Controls.Add(lblRoomNo);
            card.Controls.Add(lblDetails);

            // Tooltip - Reusing the single class-level _toolTip instance!
            string tipText = $"غرفة {room.RoomNumber} | {GetRoomTypeArabic(room.RoomType)}\n"
                               + $"الطابق: {room.Floor}  |  السعر: {room.Price:F0} د.ل/ليلة\n"
                               + $"الحالة: {statusStr}\n"
                               + $"(دابل كليك للتعديل)";
            _toolTip.SetToolTip(card, tipText);
            _toolTip.SetToolTip(lblRoomNo, tipText);
            _toolTip.SetToolTip(lblDetails, tipText);

            // Wire DoubleClick recursively to ensure seamless interaction
            EventHandler handleDoubleClick = (s, e) => RoomCard_DoubleClick(room.RoomNumber);
            card.DoubleClick       += handleDoubleClick;
            lblRoomNo.DoubleClick  += handleDoubleClick;
            lblDetails.DoubleClick += handleDoubleClick;

            Action<bool> setHover = (hovered) =>
            {
                if (isHovered != hovered)
                {
                    isHovered = hovered;
                    card.Invalidate();
                }
            };

            foreach (Control c in new Control[] { card, lblRoomNo, lblDetails })
            {
                c.MouseEnter += (s, e) => setHover(true);
                c.MouseLeave += (s, e) =>
                {
                    if (!card.ClientRectangle.Contains(card.PointToClient(Control.MousePosition)))
                        setHover(false);
                };
            }

            return card;
        }

        private void RoomCard_DoubleClick(int roomNumber)
        {
            Room room = _manager.GetRoom(roomNumber);
            if (room == null) return;

            if (room.Status == RoomStatus.NeedsCleaning || 
                room.Status == RoomStatus.Maintenance || 
                room.Status == RoomStatus.OutOfOrder)
            {
                // Toggle status to Available directly on double click!
                bool ok = _manager.UpdateRoom(room.RoomNumber, RoomStatus.Available);
                if (ok)
                {
                    RefreshAll();
                }
            }
        }



        public static string GetRoomTypeArabic(string typeName)
        {
            switch (typeName)
            {
                case "Standard": return "غرفة فردية (Single Room)";
                case "Deluxe":   return "غرفة زوجية (Double Room)";
                case "Family":   return "غرفة زوجية (Double Room)";
                case "Suite":    return "جناح (Suite)";
                default:         return typeName;
            }
        }

        // ── الفلترة ──────────────────────────────────────────────────────
        private void ApplyFilter(RoomStatus status)
        {
            // تبديل الفلتر (ضغطة ثانية تلغيه)
            _activeFilter = (_activeFilter == status) ? (RoomStatus?)null : status;
            _cardAvailable.SetActive(_activeFilter == RoomStatus.Available);
            _cardOccupied.SetActive(_activeFilter == RoomStatus.Occupied);
            _cardMaintenance.SetActive(_activeFilter == RoomStatus.Maintenance);
            _cardCleaning.SetActive(_activeFilter == RoomStatus.NeedsCleaning);
            RefreshRooms();
        }

        // ─── ترتيب الكروت الإحصائية ─────────────────────────────────────
        private void LayoutStatCards()
        {
            if (_statsPanel == null || _cardAvailable == null || _cardOccupied == null || _cardMaintenance == null || _cardCleaning == null)
                return;

            int panelW  = _statsPanel.ClientSize.Width - 32;
            int cardW   = (panelW - 30) / 4;
            int cardH   = 88;
            int y       = 10;

            StatCard[] cards = { _cardAvailable, _cardOccupied, _cardMaintenance, _cardCleaning };
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].SetBounds(16 + i * (cardW + 10), y, cardW, cardH);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutStatCards();
        }

        // ── مساعدات ──────────────────────────────────────────────────────
        public static Color GetStatusColor(RoomStatus status)
        {
            switch (status)
            {
                case RoomStatus.Available:    return ColorAvailable;
                case RoomStatus.Occupied:     return ColorOccupied;
                case RoomStatus.Maintenance:  return ColorMaintenance;
                case RoomStatus.NeedsCleaning:return ColorCleaning;
                case RoomStatus.OutOfOrder:   return ColorOutOfOrder;
                default:                      return Color.Gray;
            }
        }

        public static string GetStatusArabic(RoomStatus status)
        {
            switch (status)
            {
                case RoomStatus.Available:     return "متاحة";
                case RoomStatus.Occupied:      return "محجوزة";
                case RoomStatus.Maintenance:   return "تحت الصيانة";
                case RoomStatus.NeedsCleaning: return "تحتاج تنظيف";
                case RoomStatus.OutOfOrder:    return "خارج الخدمة (OOO)";
                default:                       return status.ToString();
            }
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  كرت إحصائي (StatCard)
    // ══════════════════════════════════════════════════════════════════════
    public class StatCard : Panel
    {
        public event Action CardClicked;

        private readonly Label _lblTitle;
        private readonly Label _lblCount;
        private readonly Label _lblIcon;
        private readonly Color _baseColor;
        private readonly Color _accentColor;
        private bool   _isHovered = false;
        private bool   _isActive = false;

        public StatCard() : this("", "", UITheme.PastelMint)
        {
        }

        public StatCard(string title, string icon, Color color)
        {
            _baseColor = color;
            _accentColor = ResolveAccentColor(title);
            BackColor   = Color.Transparent;
            Cursor      = Cursors.Hand;
            BorderStyle = BorderStyle.None;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            UpdateStyles();

            _lblIcon = new Label
            {
                Text      = icon,
                Font      = new Font("Segoe UI Emoji", 16f),
                ForeColor = _accentColor,
                AutoSize  = false,
                Bounds    = new Rectangle(16, 22, 42, 42),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            _lblCount = new Label
            {
                Text      = "0",
                Font      = UITheme.GetFont(22f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            _lblTitle = new Label
            {
                Text      = title,
                Font      = UITheme.GetFont(10.5f, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            Controls.AddRange(new Control[] { _lblIcon, _lblCount, _lblTitle });

            // أحداث الماوس
            foreach (Control c in Controls)
            {
                c.MouseEnter += (s, e) => OnMouseEnter(e);
                c.MouseLeave += (s, e) => OnMouseLeave(e);
                c.Click      += (s, e) => CardClicked?.Invoke();
            }
            Click      += (s, e) => CardClicked?.Invoke();
            MouseEnter += (s, e) => { _isHovered = true;  Invalidate(); };
            MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
        }

        private static Color ResolveAccentColor(string title)
        {
            if (title.Contains("متاح")) return UITheme.Success;
            if (title.Contains("محجوز")) return UITheme.Info;
            if (title.Contains("صيانة")) return Color.FromArgb(100, 116, 139);
            if (title.Contains("تنظيف")) return UITheme.Warning;
            return UITheme.PrimaryTeal;
        }

        public void SetCount(int count) => _lblCount.Text = count.ToString();

        public void SetActive(bool active)
        {
            if (_isActive != active)
            {
                _isActive = active;
                Invalidate();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            int w = ClientSize.Width;
            _lblIcon.Bounds  = new Rectangle(16, (ClientSize.Height - 42) / 2 + 2, 42, 42);
            _lblCount.Bounds = new Rectangle(64, 10, Math.Max(40, w - 82), 42);
            _lblTitle.Bounds = new Rectangle(64, 52, Math.Max(40, w - 82), 26);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            UITheme.DrawPastelCard(e.Graphics, ClientRectangle, _baseColor, 18, _isHovered, _isActive, _accentColor);

            // Soft circular badge behind icon
            var badgeRect = new Rectangle(16, (ClientSize.Height - 42) / 2 + 2, 42, 42);
            using (var badgeBrush = new SolidBrush(Color.FromArgb(32, _accentColor)))
            {
                e.Graphics.FillEllipse(badgeBrush, badgeRect);
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            // التحقق أن الماوس خرج فعلاً
            if (!ClientRectangle.Contains(PointToClient(MousePosition)))
            {
                _isHovered = false;
                Invalidate();
            }
            base.OnMouseLeave(e);
        }
    }


}
