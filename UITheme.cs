using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    /// <summary>
    /// Shared styling, typography cache, double-buffering, and modern card rendering helpers.
    /// </summary>
    public static class UITheme
    {
        // Unified modern hotel color palette (matched to reference dashboard design)
        public static readonly Color PrimaryTeal     = Color.FromArgb(21, 145, 155);   // Brand Deep Teal (#15919B)
        public static readonly Color PrimaryDark     = Color.FromArgb(15, 118, 126);   // Deep Hover Teal (#0F767E)
        public static readonly Color SidebarBg       = Color.FromArgb(21, 145, 155);   // Sidebar Teal (#15919B)
        public static readonly Color SidebarHover    = Color.FromArgb(45, 158, 168);   // Sidebar Hover (#2D9EA8)
        public static readonly Color SidebarActive   = Color.FromArgb(88, 171, 185);   // Active Pill Teal (#58ABB9)
        public static readonly Color HeaderBg        = Color.White;                    // Clean White Top Header
        public static readonly Color PageBg          = Color.FromArgb(235, 239, 242);  // Soft Cool Gray (#EBEFF2)
        public static readonly Color SoftTintBg      = Color.FromArgb(240, 243, 248);  // Soft Blue-Gray Tint (#F0F3F8)
        public static readonly Color CardBg          = Color.White;
        public static readonly Color CardBorder      = Color.FromArgb(226, 232, 240);  // Slate-200 (#E2E8F0)
        public static readonly Color TextDark        = Color.FromArgb(30, 41, 59);     // Slate-800 (#1E293B)
        public static readonly Color TextMuted       = Color.FromArgb(100, 116, 139);  // Slate-500 (#64748B)

        // Pastel KPI & Widget Palette
        public static readonly Color Turquoise       = Color.FromArgb(5, 211, 201);    // Vibrant Turquoise (#05D3C9)
        public static readonly Color PastelPeach     = Color.FromArgb(253, 228, 197);  // Soft Peach (#FDE4C5)
        public static readonly Color PastelBlue      = Color.FromArgb(154, 197, 252);  // Soft Periwinkle Blue (#9AC5FC)
        public static readonly Color PastelMint      = Color.FromArgb(193, 248, 190);  // Soft Mint Green (#C1F8BE)
        public static readonly Color PastelCyan      = Color.FromArgb(176, 236, 246);  // Soft Cyan (#B0ECF6)
        public static readonly Color TableHeaderBlue = Color.FromArgb(54, 150, 252);   // Sky Blue Header (#3696FC)
        public static readonly Color CoralAccent     = Color.FromArgb(231, 133, 130);  // Soft Coral Accent (#E78582)

        // Semantic Status Colors
        public static readonly Color Success         = Color.FromArgb(22, 163, 74);    // Crisp Emerald Green
        public static readonly Color Warning         = Color.FromArgb(234, 138, 18);   // Warm Amber
        public static readonly Color Danger          = Color.FromArgb(239, 68, 68);    // Alert Red
        public static readonly Color Info            = Color.FromArgb(54, 150, 252);   // Sky Blue (#3696FC)

        public static string FontFamilyName => _fontFamilyName;

        private static readonly string _fontFamilyName;
        private static readonly PropertyInfo _doubleBufferedProp = typeof(Control).GetProperty(
            "DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);

        static UITheme()
        {
            _fontFamilyName = ResolvePreferredFont();
        }

        private static string ResolvePreferredFont()
        {
            try
            {
                using (var f = new Font("Cairo", 10f))
                {
                    if (string.Equals(f.Name, "Cairo", StringComparison.OrdinalIgnoreCase))
                        return "Cairo";
                }
            }
            catch { }
            return "Segoe UI";
        }

        public static Font GetFont(float size, FontStyle style = FontStyle.Regular)
        {
            return new Font(_fontFamilyName, size, style);
        }

        /// <summary>
        /// Recursively applies the unified Cairo font and fixes WinForms RTL alignment mirroring
        /// across a control tree while preserving font size, style, and centered controls.
        /// </summary>
        public static void ApplyFont(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                try
                {
                    if (c.Font != null && !string.Equals(c.Font.Name, "Segoe UI Emoji", StringComparison.OrdinalIgnoreCase))
                    {
                        float sz = c.Font.Size > 0 ? c.Font.Size : 10f;
                        FontStyle st = c.Font.Style;
                        if (!string.Equals(c.Font.Name, _fontFamilyName, StringComparison.OrdinalIgnoreCase))
                        {
                            c.Font = GetFont(sz, st);
                        }
                    }

                    if (c is DataGridView dgv)
                    {
                        dgv.ColumnHeadersDefaultCellStyle.Font = GetFont(9.5f, FontStyle.Bold);
                        dgv.DefaultCellStyle.Font = GetFont(9.5f, FontStyle.Regular);
                    }
                }
                catch { }

                FixControlRtlAlignment(c);

                if (c.HasChildren)
                {
                    ApplyFont(c);
                }
            }
        }

        /// <summary>
        /// Fixes WinForms' RightToLeft=Yes alignment mirroring bug so Arabic text renders on the right.
        /// Idempotent: safe to invoke multiple times on the same control tree.
        /// </summary>
        public static void ApplyRtlAlignment(Control root)
        {
            if (root == null) return;
            foreach (Control c in root.Controls)
            {
                FixControlRtlAlignment(c);
                if (c.HasChildren)
                {
                    ApplyRtlAlignment(c);
                }
            }
        }

        private static void FixControlRtlAlignment(Control c)
        {
            if (c == null || c.RightToLeft != RightToLeft.Yes) return;

            try
            {
                if (c is Label lbl)
                {
                    lbl.TextAlign = FlipRightToLeftAlignment(lbl.TextAlign);
                }
                else if (c is CheckBox chk)
                {
                    chk.TextAlign = FlipRightToLeftAlignment(chk.TextAlign);
                }
                else if (c is RadioButton rdo)
                {
                    rdo.TextAlign = FlipRightToLeftAlignment(rdo.TextAlign);
                }
                else if (c is Button btn)
                {
                    btn.TextAlign = FlipRightToLeftAlignment(btn.TextAlign);
                }
                else if (c is TextBox txt)
                {
                    if (txt.TextAlign == HorizontalAlignment.Right)
                        txt.TextAlign = HorizontalAlignment.Left;
                }
                else if (c is NumericUpDown num)
                {
                    if (num.TextAlign == HorizontalAlignment.Right)
                        num.TextAlign = HorizontalAlignment.Left;
                }
                else if (c is DataGridView dgv)
                {
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = FlipDgvAlignment(dgv.ColumnHeadersDefaultCellStyle.Alignment);
                    dgv.DefaultCellStyle.Alignment = FlipDgvAlignment(dgv.DefaultCellStyle.Alignment);
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        col.DefaultCellStyle.Alignment = FlipDgvAlignment(col.DefaultCellStyle.Alignment);
                        col.HeaderCell.Style.Alignment = FlipDgvAlignment(col.HeaderCell.Style.Alignment);
                    }
                }
            }
            catch { }
        }

        private static ContentAlignment FlipRightToLeftAlignment(ContentAlignment align)
        {
            switch (align)
            {
                case ContentAlignment.TopRight: return ContentAlignment.TopLeft;
                case ContentAlignment.MiddleRight: return ContentAlignment.MiddleLeft;
                case ContentAlignment.BottomRight: return ContentAlignment.BottomLeft;
                default: return align;
            }
        }

        private static DataGridViewContentAlignment FlipDgvAlignment(DataGridViewContentAlignment align)
        {
            switch (align)
            {
                case DataGridViewContentAlignment.TopRight: return DataGridViewContentAlignment.TopLeft;
                case DataGridViewContentAlignment.MiddleRight: return DataGridViewContentAlignment.MiddleLeft;
                case DataGridViewContentAlignment.BottomRight: return DataGridViewContentAlignment.BottomLeft;
                default: return align;
            }
        }

        /// <summary>
        /// Applies unified clean styling and Cairo typography to a DataGridView.
        /// </summary>
        public static void StyleDataGridView(DataGridView dgv, Color? headerBg = null)
        {
            if (dgv == null) return;
            Color hdr = headerBg ?? PrimaryTeal;
            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(238, 242, 246);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowTemplate.Height = Math.Max(dgv.RowTemplate.Height, 38);
            dgv.ColumnHeadersHeight = Math.Max(dgv.ColumnHeadersHeight, 42);

            dgv.ColumnHeadersDefaultCellStyle.BackColor = hdr;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = hdr;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = GetFont(9.5f, FontStyle.Bold);

            dgv.DefaultCellStyle.BackColor = CardBg;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.DefaultCellStyle.Font = GetFont(9.5f, FontStyle.Regular);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = SoftTintBg;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextDark;
        }

        public static void EnableDoubleBuffer(Control control)
        {
            if (control == null || _doubleBufferedProp == null) return;
            try
            {
                _doubleBufferedProp.SetValue(control, true, null);
            }
            catch { }
        }

        public static GraphicsPath GetRoundedRectPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                path.AddRectangle(new Rectangle(rect.X, rect.Y, Math.Max(1, rect.Width), Math.Max(1, rect.Height)));
                return path;
            }

            int maxR = Math.Min(rect.Width, rect.Height) / 2;
            int r = Math.Max(0, Math.Min(radius, maxR));
            if (r <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }

            int d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        /// <summary>
        /// Draws a crisp, elevated card with soft ambient drop shadow and clean rounded border.
        /// </summary>
        public static void DrawSmoothCard(Graphics g, Rectangle rect, Color bgColor, int radius)
        {
            if (rect.Width <= 8 || rect.Height <= 8) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Soft layered drop shadow biased downward for realistic elevation
            var cardRect = new Rectangle(rect.X + 3, rect.Y + 2, rect.Width - 7, rect.Height - 7);
            if (cardRect.Width <= 2 || cardRect.Height <= 2) return;

            for (int i = 3; i >= 1; i--)
            {
                var shadowRect = new Rectangle(
                    cardRect.X - (i - 1),
                    cardRect.Y + i,
                    cardRect.Width + (i - 1) * 2,
                    cardRect.Height + (i - 1));
                using (var shadowPath = GetRoundedRectPath(shadowRect, radius + 1))
                using (var shadowBrush = new SolidBrush(Color.FromArgb(10 / i + 4, 15, 23, 42)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            using (var path = GetRoundedRectPath(cardRect, radius))
            {
                using (var brush = new SolidBrush(bgColor))
                {
                    g.FillPath(brush, path);
                }
                using (var pen = new Pen(CardBorder, 1f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        /// <summary>
        /// Draws a modern elevated card with a cleanly clipped top or side accent bar and hover/selection states.
        /// </summary>
        public static void DrawAccentCard(
            Graphics g,
            Rectangle rect,
            Color bgColor,
            Color accentColor,
            int radius = 14,
            bool isHovered = false,
            bool isSelected = false,
            bool topAccent = true)
        {
            if (rect.Width <= 10 || rect.Height <= 10) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            var cardRect = new Rectangle(rect.X + 3, rect.Y + 2, rect.Width - 7, rect.Height - 7);
            if (cardRect.Width <= 2 || cardRect.Height <= 2) return;

            // Elevation shadow (deeper on hover)
            int shadowMax = isHovered ? 4 : 3;
            for (int i = shadowMax; i >= 1; i--)
            {
                var shadowRect = new Rectangle(
                    cardRect.X - (i - 1),
                    cardRect.Y + i + (isHovered ? 1 : 0),
                    cardRect.Width + (i - 1) * 2,
                    cardRect.Height + (i - 1));
                int alpha = isHovered ? (14 / i + 5) : (10 / i + 4);
                using (var shadowPath = GetRoundedRectPath(shadowRect, radius + 1))
                using (var shadowBrush = new SolidBrush(Color.FromArgb(alpha, 15, 23, 42)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            using (var cardPath = GetRoundedRectPath(cardRect, radius))
            {
                // Fill background
                Color fill = isHovered ? BlendColors(bgColor, accentColor, 0.04f) : bgColor;
                using (var brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, cardPath);
                }

                // Clipped accent bar inside rounded shape
                var state = g.Save();
                g.SetClip(cardPath);
                using (var accentBrush = new SolidBrush(accentColor))
                {
                    if (topAccent)
                    {
                        g.FillRectangle(accentBrush, cardRect.X, cardRect.Y, cardRect.Width, 5);
                    }
                    else
                    {
                        g.FillRectangle(accentBrush, cardRect.Right - 6, cardRect.Y, 6, cardRect.Height);
                    }
                }
                g.Restore(state);

                // Crisp border or active selection outline
                Color borderCol = isSelected ? accentColor : (isHovered ? BlendColors(CardBorder, accentColor, 0.45f) : CardBorder);
                float borderW = isSelected ? 2f : 1f;
                using (var pen = new Pen(borderCol, borderW))
                {
                    g.DrawPath(pen, cardPath);
                }
            }
        }

        /// <summary>
        /// Draws a soft pastel KPI/tile card matching the reference dashboard aesthetic.
        /// </summary>
        public static void DrawPastelCard(
            Graphics g,
            Rectangle rect,
            Color bgColor,
            int radius = 16,
            bool isHovered = false,
            bool isSelected = false,
            Color? selectedBorderColor = null)
        {
            if (rect.Width <= 10 || rect.Height <= 10) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            var cardRect = new Rectangle(rect.X + 3, rect.Y + 2, rect.Width - 7, rect.Height - 7);
            if (cardRect.Width <= 2 || cardRect.Height <= 2) return;

            int shadowMax = isHovered ? 4 : 3;
            for (int i = shadowMax; i >= 1; i--)
            {
                var shadowRect = new Rectangle(
                    cardRect.X - (i - 1),
                    cardRect.Y + i + (isHovered ? 1 : 0),
                    cardRect.Width + (i - 1) * 2,
                    cardRect.Height + (i - 1));
                int alpha = isHovered ? (15 / i + 5) : (10 / i + 4);
                using (var shadowPath = GetRoundedRectPath(shadowRect, radius + 1))
                using (var shadowBrush = new SolidBrush(Color.FromArgb(alpha, 15, 23, 42)))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            using (var cardPath = GetRoundedRectPath(cardRect, radius))
            {
                Color fill = isHovered ? BlendColors(bgColor, Color.White, 0.14f) : bgColor;
                using (var brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, cardPath);
                }
                Color border = isSelected
                    ? (selectedBorderColor ?? PrimaryTeal)
                    : BlendColors(bgColor, Color.Black, isHovered ? 0.10f : 0.05f);
                float borderW = isSelected ? 2f : 1f;
                using (var pen = new Pen(border, borderW))
                {
                    g.DrawPath(pen, cardPath);
                }
            }
        }

        public static Color BlendColors(Color c1, Color c2, float ratio)
        {
            ratio = Math.Max(0f, Math.Min(1f, ratio));
            int r = (int)(c1.R * (1 - ratio) + c2.R * ratio);
            int g = (int)(c1.G * (1 - ratio) + c2.G * ratio);
            int b = (int)(c1.B * (1 - ratio) + c2.B * ratio);
            return Color.FromArgb(r, g, b);
        }

        public static void ApplyRoundedCorners(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0) return;
            using (var path = GetRoundedRectPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                control.Region = new Region(path);
            }
        }
    }

    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);
            UpdateStyles();
        }
    }
}
