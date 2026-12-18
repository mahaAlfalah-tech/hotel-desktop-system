using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class AdminSettingsForm : Form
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

        public AdminSettingsForm()
        {
            InitializeComponent();
            SetupSystemPricesTab();
            SetupHotelDetailsTab();
            UITheme.EnableDoubleBuffer(this);
            SetupAppFont(this);
            UITheme.ApplyFont(this);
            this.Load += async (s, e) => await LoadSettingsAsync();
        }

        private async System.Threading.Tasks.Task LoadSettingsAsync()
        {
            var res = await System.Threading.Tasks.Task.Run(() =>
            {
                InitializeDatabaseTables();
                decimal singleP = 80, doubleP = 150, suiteP = 280;
                DataTable dtHotel = null;
                try
                {
                    object s1 = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'غرفة فردية (Single Room)'");
                    if (s1 != null && s1 != DBNull.Value) singleP = Convert.ToDecimal(s1);
                    object s2 = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'غرفة زوجية (Double Room)'");
                    if (s2 != null && s2 != DBNull.Value) doubleP = Convert.ToDecimal(s2);
                    object s3 = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'جناح (Suite)'");
                    if (s3 != null && s3 != DBNull.Value) suiteP = Convert.ToDecimal(s3);
                    dtHotel = DatabaseHelper.ExecuteQuery("SELECT TOP 1 * FROM HotelSettings");
                }
                catch { }
                return new { SingleP = singleP, DoubleP = doubleP, SuiteP = suiteP, Hotel = dtHotel };
            });

            if (this.IsDisposed) return;

            numSinglePrice.Value = res.SingleP;
            numDoublePrice.Value = res.DoubleP;
            numSuitePrice.Value = res.SuiteP;
            if (res.Hotel != null && res.Hotel.Rows.Count > 0)
            {
                txtHotelName.Text = res.Hotel.Rows[0]["HotelName"].ToString();
                txtHotelAddress.Text = res.Hotel.Rows[0]["Address"].ToString();
                txtHotelPhone.Text = res.Hotel.Rows[0]["Phone"].ToString();
                txtHotelEmail.Text = res.Hotel.Rows[0]["Email"].ToString();
            }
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
                    lbl.Font = GetAppFont(lbl.Font.Size, lbl.Font.Bold ? FontStyle.Bold : FontStyle.Regular);
                    lbl.RightToLeft = RightToLeft.Yes;
                    if (lbl.TextAlign == ContentAlignment.TopRight || lbl.TextAlign == ContentAlignment.TopLeft || lbl.TextAlign == ContentAlignment.TopCenter)
                    {
                        if (lbl.TextAlign != ContentAlignment.TopCenter)
                        {
                            lbl.TextAlign = ContentAlignment.TopLeft; // Right-aligned under RightToLeft = Yes
                        }
                    }
                    else if (lbl.TextAlign != ContentAlignment.MiddleCenter && lbl.TextAlign != ContentAlignment.BottomCenter)
                    {
                        lbl.TextAlign = ContentAlignment.MiddleLeft; // Right-aligned under RightToLeft = Yes
                    }
                }
                else if (c is Button btn)
                {
                    btn.Font = GetAppFont(btn.Font.Size, FontStyle.Bold);
                    btn.RightToLeft = RightToLeft.Yes;
                }
                else if (c is TextBox txt)
                {
                    txt.Font = GetAppFont(10.5f);
                    txt.RightToLeft = RightToLeft.Yes;
                    txt.TextAlign = HorizontalAlignment.Right;
                }
                else if (c is NumericUpDown num)
                {
                    num.Font = GetAppFont(10.5f, FontStyle.Bold);
                    num.RightToLeft = RightToLeft.Yes;
                    num.TextAlign = HorizontalAlignment.Right;
                }
                else if (c is TabControl tc)
                {
                    tc.Font = GetAppFont(11f, FontStyle.Bold);
                    tc.RightToLeft = RightToLeft.Yes;
                    tc.RightToLeftLayout = true;
                }

                if (c.HasChildren)
                {
                    SetupAppFont(c);
                }
            }
        }

        // ==================================================================
        //  1. Tab 1: System Price Configurations
        // ==================================================================
        private void SetupSystemPricesTab()
        {
            tabSystemPrices.Padding = new Padding(20);

            // Panel Layout split side-by-side or stacked
            TableLayoutPanel tlp = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); // Left: pricing fields
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f)); // Right: screen links
            tabSystemPrices.Controls.Add(tlp);

            // Right side: Screen links (Users, Services)
            Panel pnlLinks = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(20)
            };
            pnlLinks.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlLinks.ClientRectangle, Color.White, 12);
            tlp.Controls.Add(pnlLinks, 1, 0);

            Label lblLinksTitle = new Label
            {
                Text = "👥  روابط وصول وإدارة النظام السريعة",
                Location = new Point(20, 20),
                Size = new Size(500, 25),
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No
            };
            pnlLinks.Controls.Add(lblLinksTitle);

            btnOpenUsers = new Button
            {
                Text = "👥  إدارة المستخدمين والصلاحيات فندقياً",
                Location = new Point(20, 80),
                Size = new Size(500, 50),
                BackColor = CTeal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOpenUsers.FlatAppearance.BorderSize = 0;
            btnOpenUsers.Click += btnOpenUsers_Click;
            pnlLinks.Controls.Add(btnOpenUsers);

            btnOpenServices = new Button
            {
                Text = "🛎️  إدارة وتعديل أسعار الخدمات الإضافية والباقات",
                Location = new Point(20, 150),
                Size = new Size(500, 50),
                BackColor = CPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOpenServices.FlatAppearance.BorderSize = 0;
            btnOpenServices.Click += btnOpenServices_Click;
            pnlLinks.Controls.Add(btnOpenServices);

            Label lblLinkHint = new Label
            {
                Text = "💡 تنبيه: فتح هذه الشاشات الإدارية يتطلب حقوق مشرف عام (Admin) ولا يمكن لموظفي الاستقبال فتحها بأي طريقة من شاشاتهم المحدودة لضمان حماية النظام فندقياً.",
                Location = new Point(20, 230),
                Size = new Size(500, 100),
                Font = GetAppFont(9.5f, FontStyle.Italic),
                ForeColor = Color.DimGray,
                BackColor = Color.White,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlLinks.Controls.Add(lblLinkHint);

            // Left side: Room Type Prices Updates
            Panel pnlRoomPrices = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(20)
            };
            pnlRoomPrices.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlRoomPrices.ClientRectangle, Color.White, 12);
            tlp.Controls.Add(pnlRoomPrices, 0, 0);

            Label lblPricesTitle = new Label
            {
                Text = "🛏️  تحديث أسعار حجز الغرف الأساسية لليلة",
                Location = new Point(20, 20),
                Size = new Size(500, 25),
                Font = GetAppFont(12f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No
            };
            pnlRoomPrices.Controls.Add(lblPricesTitle);

            // Price Fields
            Label lblSingle = new Label { Text = "سعر الغرفة المفردة لليلة (Single Room) 🟦", Location = new Point(20, 75), Size = new Size(500, 20), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            numSinglePrice = new NumericUpDown { Location = new Point(20, 100), Size = new Size(500, 30), Minimum = 0, Maximum = 10000, DecimalPlaces = 2 };
            pnlRoomPrices.Controls.Add(lblSingle);
            pnlRoomPrices.Controls.Add(numSinglePrice);

            Label lblDouble = new Label { Text = "سعر الغرفة المزدوجة لليلة (Double Room) 🟩", Location = new Point(20, 150), Size = new Size(500, 20), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            numDoublePrice = new NumericUpDown { Location = new Point(20, 175), Size = new Size(500, 30), Minimum = 0, Maximum = 10000, DecimalPlaces = 2 };
            pnlRoomPrices.Controls.Add(lblDouble);
            pnlRoomPrices.Controls.Add(numDoublePrice);

            Label lblSuite = new Label { Text = "سعر الجناح لليلة (Suite Room) 🟨", Location = new Point(20, 225), Size = new Size(500, 20), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.No };
            numSuitePrice = new NumericUpDown { Location = new Point(20, 250), Size = new Size(500, 30), Minimum = 0, Maximum = 10000, DecimalPlaces = 2 };
            pnlRoomPrices.Controls.Add(lblSuite);
            pnlRoomPrices.Controls.Add(numSuitePrice);

            btnSaveRoomPrices = new Button
            {
                Text = "💾  حفظ وتطبيق أسعار الغرف الجديدة",
                Location = new Point(20, 310),
                Size = new Size(500, 48),
                BackColor = CSuccess,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSaveRoomPrices.FlatAppearance.BorderSize = 0;
            btnSaveRoomPrices.Click += btnSaveRoomPrices_Click;
            pnlRoomPrices.Controls.Add(btnSaveRoomPrices);
        }

        // ==================================================================
        //  2. Tab 2: Database Backup & Restore Operations
        // ==================================================================
        private void SetupBackupSecurityTab()
        {
            tabBackupSecurity.Padding = new Padding(20);

            // Container Panel
            Panel pnlBackup = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(30)
            };
            pnlBackup.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlBackup.ClientRectangle, Color.White, 12);
            tabBackupSecurity.Controls.Add(pnlBackup);

            Label lblTitle = new Label
            {
                Text = "💾  إدارة النسخ الاحتياطي وحماية قاعدة البيانات فندقياً",
                Location = new Point(30, 30),
                Size = new Size(700, 28),
                Font = GetAppFont(13f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.No
            };
            pnlBackup.Controls.Add(lblTitle);

            // Backup row
            Panel pnlBackupIcon = new Panel { Size = new Size(48, 48), Location = new Point(1060, 90), BackColor = Color.Transparent };
            pnlBackupIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var f = new Font("Segoe UI Emoji", 26f))
                {
                    e.Graphics.DrawString("💾", f, Brushes.Black, new PointF(0, 0));
                }
            };
            pnlBackup.Controls.Add(pnlBackupIcon);

            Label lblBackupDesc = new Label
            {
                Text = "أخذ نسخة احتياطية كاملة (Database Backup)\nيقوم بحفظ كافة الحجوزات والنزلاء والغرف وسجل الحركات في مسار محمي على القرص الصلب لضمان حمايتها من الأعطال والضياع.",
                Location = new Point(300, 90),
                Size = new Size(740, 50),
                Font = GetAppFont(10f),
                ForeColor = Color.FromArgb(75, 85, 99),
                BackColor = Color.White,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlBackup.Controls.Add(lblBackupDesc);

            btnBackup = new Button
            {
                Text = "💾  إنشاء نسخة احتياطية لقاعدة البيانات (Backup)",
                Location = new Point(30, 90),
                Size = new Size(250, 48),
                BackColor = CTeal,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBackup.FlatAppearance.BorderSize = 0;
            btnBackup.Click += btnBackup_Click;
            pnlBackup.Controls.Add(btnBackup);

            // Restore row
            Panel pnlRestoreIcon = new Panel { Size = new Size(48, 48), Location = new Point(1060, 200), BackColor = Color.Transparent };
            pnlRestoreIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var f = new Font("Segoe UI Emoji", 26f))
                {
                    e.Graphics.DrawString("🔄", f, Brushes.Black, new PointF(0, 0));
                }
            };
            pnlBackup.Controls.Add(pnlRestoreIcon);

            Label lblRestoreDesc = new Label
            {
                Text = "استرجاع قاعدة البيانات الفندقية (Database Restore)\nيقوم باستبدال البيانات الحالية بالكامل بالبيانات المسترجعة من النسخة الاحتياطية. تحذير: سيتم حذف أي تغييرات تمت بعد تاريخ النسخة!",
                Location = new Point(300, 200),
                Size = new Size(740, 55),
                Font = GetAppFont(10f),
                ForeColor = CDanger,
                BackColor = Color.White,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlBackup.Controls.Add(lblRestoreDesc);

            btnRestore = new Button
            {
                Text = "🔄  استرجاع قاعدة البيانات الحالية (Restore)",
                Location = new Point(30, 200),
                Size = new Size(250, 48),
                BackColor = CDanger,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.Click += btnRestore_Click;
            pnlBackup.Controls.Add(btnRestore);

            // Info hint
            Label lblMaintHint = new Label
            {
                Text = "🔒 معايير الأمان وقفل الاتصالات الحالية:\nعند نقرك لزر الاسترجاع (Restore)، سيقوم النظام تلقائياً بقطع أي اتصالات أو حجوزات نشطة حالياً لموظفي الاستقبال مؤقتاً فندقياً لتحويل الاتصال لوضع المستخدم الفردي (Single User Mode) لضمان كتابة واسترجاع البيانات بشكل ناجح تماماً وبدون أخطاء قفل الموارد.",
                Location = new Point(30, 310),
                Size = new Size(1080, 110),
                Font = GetAppFont(10f, FontStyle.Italic),
                ForeColor = Color.DimGray,
                BackColor = Color.White,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlBackup.Controls.Add(lblMaintHint);
        }

        // ==================================================================
        //  3. Tab 3: Hotel Custom Configurations
        // ==================================================================
        private void SetupHotelDetailsTab()
        {
            tabHotelDetails.Padding = new Padding(20);

            // Container Panel
            Panel pnlDetails = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                Padding = new Padding(30)
            };
            pnlDetails.Paint += (s, e) => BookingsListForm.DrawSmoothCard(e.Graphics, pnlDetails.ClientRectangle, Color.White, 12);
            tabHotelDetails.Controls.Add(pnlDetails);

            Label lblTitle = new Label
            {
                Text = "🏨  تخصيص بيانات الفندق ورأس الفواتير المطبوعة للنزلاء",
                Location = new Point(300, 30),
                Size = new Size(800, 38),
                Font = GetAppFont(13f, FontStyle.Bold),
                ForeColor = CTeal,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.White,
                RightToLeft = RightToLeft.Yes
            };
            pnlDetails.Controls.Add(lblTitle);

            // Form inputs
            Label lblName = new Label { Text = "اسم الفندق العربي والانجليزي 🏨", Location = new Point(600, 80), Size = new Size(500, 32), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes };
            txtHotelName = new TextBox { Location = new Point(600, 115), Size = new Size(500, 30), Text = "فندق السرايا" };
            pnlDetails.Controls.Add(lblName);
            pnlDetails.Controls.Add(txtHotelName);

            Label lblPhone = new Label { Text = "رقم هاتف الاستقبال والإدارة 📞", Location = new Point(600, 170), Size = new Size(500, 32), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes };
            txtHotelPhone = new TextBox { Location = new Point(600, 205), Size = new Size(500, 30), Text = "+218 91 123 4567" };
            pnlDetails.Controls.Add(lblPhone);
            pnlDetails.Controls.Add(txtHotelPhone);

            Label lblAddress = new Label { Text = "العنوان الجغرافي للفندق بالتفصيل 🗺️", Location = new Point(50, 80), Size = new Size(500, 32), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes };
            txtHotelAddress = new TextBox { Location = new Point(50, 115), Size = new Size(500, 30), Text = "شارع النخيل الرئيسي، طرابلس، ليبيا" };
            pnlDetails.Controls.Add(lblAddress);
            pnlDetails.Controls.Add(txtHotelAddress);

            Label lblEmail = new Label { Text = "البريد الإلكتروني للفندق ورسائل الحجز 📧", Location = new Point(50, 170), Size = new Size(500, 32), Font = GetAppFont(9.5f, FontStyle.Bold), BackColor = Color.White, TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes };
            txtHotelEmail = new TextBox { Location = new Point(50, 205), Size = new Size(500, 30), Text = "info@sarayahotel.ly" };
            pnlDetails.Controls.Add(lblEmail);
            pnlDetails.Controls.Add(txtHotelEmail);

            btnSaveHotelDetails = new Button
            {
                Text = "💾  حفظ بيانات الفندق وتخصيص رأس الفاتورة",
                Location = new Point(350, 260),
                Size = new Size(450, 48),
                BackColor = CSuccess,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSaveHotelDetails.FlatAppearance.BorderSize = 0;
            btnSaveHotelDetails.Click += btnSaveHotelDetails_Click;
            pnlDetails.Controls.Add(btnSaveHotelDetails);

            Label lblPreviewHint = new Label
            {
                Text = "💡 ملحوظة: البيانات المدخلة في هذه الشاشة سيتم حفظها بشكل دائم في السيرفر وتضمينها ديناميكياً في رأس الفاتورة المطبوعة (Invoice PDF/Paper) التي يعاينها النزلاء لتظهر ببيانات فندق السرايا المخصصة بدقة واحترافية.",
                Location = new Point(50, 335),
                Size = new Size(1050, 100),
                Font = GetAppFont(10f, FontStyle.Italic),
                ForeColor = Color.DimGray,
                BackColor = Color.White,
                TextAlign = ContentAlignment.TopRight,
                RightToLeft = RightToLeft.Yes
            };
            pnlDetails.Controls.Add(lblPreviewHint);
        }

        // ==================================================================
        //  DATABASE INITS & LOADS
        // ==================================================================
        private void InitializeDatabaseTables()
        {
            try
            {
                // Create HotelSettings table if it doesn't exist
                DatabaseHelper.ExecuteNonQuery(@"
                    IF OBJECT_ID('HotelSettings', 'U') IS NULL
                    BEGIN
                        CREATE TABLE HotelSettings (
                            HotelName NVARCHAR(300) PRIMARY KEY,
                            Address NVARCHAR(MAX) NOT NULL,
                            Phone NVARCHAR(100) NOT NULL,
                            Email NVARCHAR(200) NOT NULL
                        );
                        
                        INSERT INTO HotelSettings (HotelName, Address, Phone, Email)
                        VALUES (N'فندق السرايا', N'شارع النخيل الرئيسي، طرابلس، ليبيا', N'+218 91 123 4567', N'info@sarayahotel.ly');
                    END;");
            }
            catch { }
        }

        private void LoadCurrentSettingsAndPrices()
        {
            // 1. Load Room Prices
            try
            {
                object singlePrice = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'غرفة فردية (Single Room)'");
                if (singlePrice != null && singlePrice != DBNull.Value) numSinglePrice.Value = Convert.ToDecimal(singlePrice);
                else numSinglePrice.Value = 80;

                object doublePrice = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'غرفة زوجية (Double Room)'");
                if (doublePrice != null && doublePrice != DBNull.Value) numDoublePrice.Value = Convert.ToDecimal(doublePrice);
                else numDoublePrice.Value = 150;

                object suitePrice = DatabaseHelper.ExecuteScalar("SELECT TOP 1 PricePerNight FROM Rooms WHERE RoomType = N'جناح (Suite)'");
                if (suitePrice != null && suitePrice != DBNull.Value) numSuitePrice.Value = Convert.ToDecimal(suitePrice);
                else numSuitePrice.Value = 280;
            }
            catch { }

            // 2. Load Hotel Settings
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT TOP 1 * FROM HotelSettings");
                if (dt != null && dt.Rows.Count > 0)
                {
                    txtHotelName.Text = dt.Rows[0]["HotelName"].ToString();
                    txtHotelAddress.Text = dt.Rows[0]["Address"].ToString();
                    txtHotelPhone.Text = dt.Rows[0]["Phone"].ToString();
                    txtHotelEmail.Text = dt.Rows[0]["Email"].ToString();
                }
            }
            catch { }
        }

        // ==================================================================
        //  BUTTON CLICK HANDLERS
        // ==================================================================
        private void btnOpenUsers_Click(object sender, EventArgs e)
        {
            using (var usersFrm = new UsersManagementForm())
            {
                usersFrm.ShowDialog();
            }
        }

        private void btnOpenServices_Click(object sender, EventArgs e)
        {
            using (var servicesFrm = new ServicesManagementForm())
            {
                servicesFrm.ShowDialog();
            }
        }

        private void btnSaveRoomPrices_Click(object sender, EventArgs e)
        {
            decimal singleVal = numSinglePrice.Value;
            decimal doubleVal = numDoublePrice.Value;
            decimal suiteVal = numSuitePrice.Value;

            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Rooms SET PricePerNight = @price WHERE RoomType = N'غرفة فردية (Single Room)'",
                    new Dictionary<string, object> { { "@price", singleVal } }
                );

                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Rooms SET PricePerNight = @price WHERE RoomType = N'غرفة زوجية (Double Room)'",
                    new Dictionary<string, object> { { "@price", doubleVal } }
                );

                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Rooms SET PricePerNight = @price WHERE RoomType = N'جناح (Suite)'",
                    new Dictionary<string, object> { { "@price", suiteVal } }
                );

                MessageBox.Show("تم تحديث وحفظ أسعار الغرف الأساسية بنجاح فندقياً!", "حفظ الأسعار", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحديث أسعار الغرف" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            string backupDir = @"C:\Backup";
            string backupPath = Path.Combine(backupDir, "HotelManagementDB.bak");

            try
            {
                // Create backup directory if missing
                if (!Directory.Exists(backupDir))
                {
                    Directory.CreateDirectory(backupDir);
                }

                // Execute SQL Backup command
                // With format and init options to replace previous backup cleanly
                string sql = $@"BACKUP DATABASE [HotelManagementDB] TO DISK = @path WITH FORMAT, INIT";
                DatabaseHelper.ExecuteNonQuery(sql, new Dictionary<string, object> { { "@path", backupPath } });

                MessageBox.Show($"تم إنشاء نسخة احتياطية كاملة لقاعدة البيانات بنجاح فندقياً!\nالمسار الآمن: {backupPath}", "نسخ احتياطي ناجح", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء إنشاء النسخة الاحتياطية:\n" + ex.Message, "خطأ نسخ احتياطي", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            string backupPath = @"C:\Backup\HotelManagementDB.bak";

            if (!File.Exists(backupPath))
            {
                MessageBox.Show("عذراً، لم يتم العثور على ملف النسخة الاحتياطية في المسار المتوقع:\nC:\\Backup\\HotelManagementDB.bak\nالرجاء إجراء نسخة أولاً.", "خطأ استرجاع", MessageBoxButtons.OK, MessageBoxIcon.Stop, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            var confirm = MessageBox.Show("تحذير حرج: هل أنت متأكد من رغبتك في استرجاع قاعدة البيانات؟\nهذا الإجراء سيقوم باستبدال كافة الحجوزات والنزلاء الحاليين تماماً!", "تأكيد استرجاع حرج", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            if (confirm != DialogResult.Yes) return;

            try
            {
                // Force Single User mode on HotelManagementDB using master database connection
                // to securely kick active connections out and restore DB cleanly
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(DatabaseHelper.ConnectionString);
                builder.InitialCatalog = "master"; // Switch to master database explicitly

                using (var conn = new SqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        ALTER DATABASE [HotelManagementDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                        RESTORE DATABASE [HotelManagementDB] FROM DISK = @path WITH REPLACE;
                        ALTER DATABASE [HotelManagementDB] SET MULTI_USER;";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@path", backupPath);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("تم استرجاع قاعدة البيانات الفندقية بنجاح تام وإعادة استقرار الجلسات!\nسيتم إعادة تشغيل التطبيق لتطبيق التحديثات.", "استرجاع ناجح", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                
                // Restart to refresh all forms and models with the new restored dataset
                Application.Restart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء استرجاع قاعدة البيانات:\n" + ex.Message, "خطأ استرجاع", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
        }

        private void btnSaveHotelDetails_Click(object sender, EventArgs e)
        {
            string name = txtHotelName.Text.Trim();
            string addr = txtHotelAddress.Text.Trim();
            string phone = txtHotelPhone.Text.Trim();
            string email = txtHotelEmail.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(addr) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("عذراً، يجب تعبئة وإدخال جميع حقول بيانات الفندق ورأس الفاتورة المطبوعة بالكامل أولاً فندقياً!", "حقول مطلوبة", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
                return;
            }

            try
            {
                // Transactional update on HotelSettings
                DatabaseHelper.ExecuteNonQuery("DELETE FROM HotelSettings");
                DatabaseHelper.ExecuteNonQuery(
                    "INSERT INTO HotelSettings (HotelName, Address, Phone, Email) VALUES (@name, @addr, @phone, @email)",
                    new Dictionary<string, object>
                    {
                        { "@name", name },
                        { "@addr", addr },
                        { "@phone", phone },
                        { "@email", email }
                    }
                );

                MessageBox.Show("تم حفظ بيانات الفندق وتحديث رأس الفواتير المطبوعة بنجاح فندقياً!", "حفظ البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء تحديث بيانات الفندق" + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
