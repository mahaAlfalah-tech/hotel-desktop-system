using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    /// <summary>
    /// شاشة النزلاء - placeholder جاهز للتوسعة المستقبلية
    /// </summary>
    public class GuestsControl : UserControl
    {
        private readonly HotelManager _manager;

        public GuestsControl(HotelManager manager)
        {
            _manager  = manager;
            Dock      = DockStyle.Fill;
            BackColor = UITheme.PageBg;
            BuildUI();
            UITheme.ApplyFont(this);
        }

        private void BuildUI()
        {
            // ── عنوان الصفحة ──────────────────────────────────────────────
            var titlePanel = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 64,
                BackColor = UITheme.PageBg
            };
            var titleLabel = new Label
            {
                Text        = "👥  النزلاء",
                Font        = UITheme.GetFont(18f, FontStyle.Bold),
                ForeColor   = UITheme.TextDark,
                AutoSize    = true,
                Location    = new Point(24, 16),
                RightToLeft = RightToLeft.Yes
            };
            titlePanel.Controls.Add(titleLabel);

            // ── بطاقة احصائية بسيطة ───────────────────────────────────────
            var infoCard = new Panel
            {
                Size      = new Size(400, 200),
                BackColor = Color.White,
                Anchor    = AnchorStyles.None
            };
            StyleCard(infoCard);

            // تمركز الكارد في المنتصف
            infoCard.Location = new Point(
                (ClientSize.Width - infoCard.Width) / 2,
                (ClientSize.Height - infoCard.Height) / 2
            );
            Resize += (s, e) =>
            {
                infoCard.Location = new Point(
                    (ClientSize.Width  - infoCard.Width)  / 2,
                    (ClientSize.Height - infoCard.Height) / 2
                );
            };

            var comingSoon = new Label
            {
                Text        = "🚀\nقريباً – إدارة النزلاء\n\nسيتم ربط هذه الشاشة بغرف الفندق\nلتتبع حجوزات النزلاء وتسجيل الدخول والخروج",
                Font        = UITheme.GetFont(11f),
                ForeColor   = UITheme.TextMuted,
                Dock        = DockStyle.Fill,
                TextAlign   = ContentAlignment.MiddleCenter,
                RightToLeft = RightToLeft.Yes
            };
            infoCard.Controls.Add(comingSoon);

            Controls.Add(infoCard);
            Controls.Add(titlePanel);
        }

        private static void StyleCard(Panel card)
        {
            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                var g    = e.Graphics;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using (var pen = new Pen(Color.FromArgb(230, 230, 230), 1))
                    g.DrawRectangle(pen, rect);
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // GuestsControl
            // 
            this.Name = "GuestsControl";
            this.Size = new System.Drawing.Size(320, 258);
            this.ResumeLayout(false);

        }
    }
}
