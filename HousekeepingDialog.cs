using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    /// <summary>
    /// نافذة اعتماد التنظيف الجماعي للغرف - الجزء الرابع من نظام التحديث التلقائي للحالات
    /// تسمح لفريق الاستقبال / الإدارة بتأكيد انتهاء تنظيف كل غرفة وتحويلها إلى "متاحة"
    /// </summary>
    public partial class HousekeepingDialog : Form
    {
        // ─── حدث يُطلق عند اعتماد تنظيف غرفة ────────────────────────────────
        public event Action<int> RoomMarkedClean;

        private readonly List<Room> _dirtyRooms;
        private int                _pendingCount;

        public HousekeepingDialog(List<Room> dirtyRooms)
        {
            _dirtyRooms   = new List<Room>(dirtyRooms);
            _pendingCount = dirtyRooms.Count;

            // ── إعداد النافذة ──────────────────────────────────────────────
            Text              = "🧹  اعتماد التنظيف - Housekeeping Verification";
            Size              = new Size(700, 560);
            MinimumSize       = new Size(600, 480);
            StartPosition     = FormStartPosition.CenterParent;
            FormBorderStyle   = FormBorderStyle.FixedDialog;
            MaximizeBox       = false;
            MinimizeBox       = false;
            BackColor         = UITheme.PageBg;
            RightToLeft       = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font              = UITheme.GetFont(10f);

            BuildUI();
            UITheme.ApplyFont(this);
        }

        private void BuildUI()
        {
            InitializeComponent();
            _lblPendingCount.Text = GetPendingText();
            _pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.CardBorder, 1))
                    e.Graphics.DrawLine(pen, 0, 0, _pnlFooter.Width, 0);
            };
            _btnClose.Click += (s, e) => Close();
            PopulateCards();
        }

        // ══════════════════════════════════════════════════════════════════
        //  تعبئة بطاقات الغرف
        // ══════════════════════════════════════════════════════════════════
        private void PopulateCards()
        {
            _cardsFlow.Controls.Clear();

            foreach (var room in _dirtyRooms.OrderBy(r => r.RoomNumber))
            {
                var card = CreateRoomCard(room);
                _cardsFlow.Controls.Add(card);
            }
        }

        private Panel CreateRoomCard(Room room)
        {
            // لون البطاقة: برتقالي كريمي للغرف المنتظرة
            var cleaningColor = RoomsControl.ColorCleaning;
            var doneColor     = Color.FromArgb(220, 245, 225); // أخضر عند الانتهاء

            var card = new Panel
            {
                Size      = new Size(180, 130),
                Margin    = new Padding(8),
                BackColor = cleaningColor,
                Tag       = room.RoomNumber,
                Cursor    = Cursors.Default
            };

            // رسم زوايا مستديرة وظل خفيف
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var pen = new Pen(Color.FromArgb(60, 0, 0, 0), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            // خانة اختيار لتحديد مجموعة غرف
            var chkSelect = new CheckBox
            {
                Name      = $"chkSelect_{room.RoomNumber}",
                Text      = "",
                Location  = new Point(12, 10),
                Size      = new Size(20, 20),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            // رقم الغرفة
            var lblRoom = new Label
            {
                Text      = $"غرفة  {room.RoomNumber}",
                Font      = new Font("Cairo", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Dock      = DockStyle.Top,
                Height    = 36,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // نوع الغرفة والطابق
            var lblType = new Label
            {
                Text      = $"{RoomsControl.GetRoomTypeArabic(room.RoomType)}\nالطابق {room.Floor}",
                Font      = new Font("Cairo", 9f),
                ForeColor = Color.FromArgb(80, 80, 80),
                Dock      = DockStyle.Top,
                Height    = 38,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            // زر الاعتماد الفردي
            var btnClean = new Button
            {
                Name      = $"btnClean_{room.RoomNumber}",
                Text      = "✅  تأكيد الانتهاء",
                Dock      = DockStyle.Bottom,
                Height    = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                Font      = new Font("Cairo", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnClean.FlatAppearance.BorderSize = 0;
            btnClean.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 139, 77);

            int roomNo = room.RoomNumber;
            btnClean.Click += (s, e) =>
            {
                // إطلاق الحدث لتحديث قاعدة البيانات
                RoomMarkedClean?.Invoke(roomNo);

                // تعطيل الزر وتلوين البطاقة باللون الأخضر لتأكيد الانتهاء
                btnClean.Enabled   = false;
                btnClean.Text      = "✔  تم الاعتماد";
                btnClean.BackColor = Color.FromArgb(149, 165, 166);
                card.BackColor     = doneColor;
                lblRoom.ForeColor  = Color.FromArgb(39, 174, 96);

                // إخفاء خيار التحديد بعد الاعتماد
                chkSelect.Enabled  = false;
                chkSelect.Checked  = false;
                chkSelect.Visible  = false;

                // تحديث العداد
                _pendingCount = Math.Max(0, _pendingCount - 1);
                _lblPendingCount.Text = GetPendingText();
            };

            card.Controls.Add(chkSelect);
            card.Controls.Add(btnClean);
            card.Controls.Add(lblType);
            card.Controls.Add(lblRoom);

            return card;
        }

        // ══════════════════════════════════════════════════════════════════
        //  اعتماد تنظيف جميع الغرف دفعة واحدة
        // ══════════════════════════════════════════════════════════════════
        private void BtnMarkAll_Click(object sender, EventArgs e)
        {
            int cleanedCount = 0;

            // البحث عن كل الأزرار غير المعطّلة وتفعيلها
            foreach (Panel card in _cardsFlow.Controls.OfType<Panel>())
            {
                var btn = card.Controls.OfType<Button>().FirstOrDefault(b => b.Enabled && b.Name.StartsWith("btnClean_"));
                if (btn != null)
                {
                    btn.PerformClick();
                    cleanedCount++;
                }
            }

            if (cleanedCount > 0)
            {
                MessageBox.Show(
                    $"✅  تم اعتماد تنظيف {cleanedCount} غرفة بنجاح!\nجميع الغرف أصبحت متاحة للحجز.",
                    "اعتماد التنظيف الجماعي",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                );
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  اعتماد تنظيف الغرف المحددة بالصح فقط
        // ══════════════════════════════════════════════════════════════════
        private void BtnCleanSelected_Click(object sender, EventArgs e)
        {
            int cleanedCount = 0;

            foreach (Panel card in _cardsFlow.Controls.OfType<Panel>())
            {
                var chk = card.Controls.OfType<CheckBox>().FirstOrDefault(c => c.Checked && c.Name.StartsWith("chkSelect_"));
                if (chk != null)
                {
                    var btn = card.Controls.OfType<Button>().FirstOrDefault(b => b.Enabled && b.Name.StartsWith("btnClean_"));
                    if (btn != null)
                    {
                        btn.PerformClick();
                        cleanedCount++;
                    }
                }
            }

            if (cleanedCount > 0)
            {
                MessageBox.Show(
                    $"✅  تم اعتماد تنظيف {cleanedCount} غرف محددة بنجاح!\nالغرف أصبحت متاحة للحجز.",
                    "اعتماد التنظيف للمحدد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                );
            }
            else
            {
                MessageBox.Show(
                    "⚠️  لم يتم تحديد أي غرف لاعتماد تنظيفها.\nيرجى تحديد غرف أولاً عن طريق وضع علامة الصح عليها.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                );
            }
        }

        // ══════════════════════════════════════════════════════════════════
        //  مساعدات
        // ══════════════════════════════════════════════════════════════════
        private string GetPendingText()
        {
            if (_pendingCount == 0)
                return "✅  تم اعتماد جميع الغرف - All rooms verified";
            return $"في الانتظار: {_pendingCount} غرفة تحتاج اعتماد تنظيف";
        }
    }
}
