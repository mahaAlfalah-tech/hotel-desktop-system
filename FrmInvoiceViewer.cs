using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace HotelManagementSystem
{
    public partial class FrmInvoiceViewer : Form
    {
        private readonly string _bookingRef;
        private InvoiceViewModel _invoice;
        private Image _logoImage;

        // Viewer UI controls
        private Panel _pnlToolbar;
        private Label _lblTitle;
        private Label _lblZoom;
        private Panel _pnlCanvasScroll;
        private InvoicePaperCanvas _paperCanvas;
        private float _zoom = 0.92f;

        // A4 logical dimensions at 96/100 DPI
        private const int PageWidth = 827;
        private const int PageHeight = 1169;

        public FrmInvoiceViewer(string bookingRef)
        {
            _bookingRef = bookingRef ?? string.Empty;
            InitializeComponent();
            UITheme.EnableDoubleBuffer(this);
            LoadLogo();
            BuildViewerUI();
            this.Load += (s, e) => ReloadInvoice();
            this.FormClosed += (s, e) =>
            {
                _logoImage?.Dispose();
                _logoImage = null;
            };
        }

        private void LoadLogo()
        {
            try
            {
                string asmDir = Path.GetDirectoryName(typeof(FrmInvoiceViewer).Assembly.Location) ?? Application.StartupPath;
                string[] candidates =
                {
                    Path.Combine(Application.StartupPath, "logo.png"),
                    Path.Combine(asmDir, "logo.png"),
                    Path.Combine(asmDir, "..\\..\\logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\logo.png")
                };

                foreach (string path in candidates)
                {
                    if (File.Exists(path))
                    {
                        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                        {
                            _logoImage = Image.FromStream(fs);
                        }
                        break;
                    }
                }
            }
            catch { }
        }

        private void BuildViewerUI()
        {
            this.Text = "الفاتورة الفندقية المعتمدة - حجز رقم: " + _bookingRef;
            this.Size = new Size(1060, 860);
            this.MinimumSize = new Size(860, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = UITheme.PageBg;
            this.Font = UITheme.GetFont(10f);

            // Top Toolbar
            _pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = UITheme.HeaderBg,
                Padding = new Padding(16, 10, 16, 10)
            };
            _pnlToolbar.Paint += (s, e) =>
            {
                using (var pen = new Pen(UITheme.CardBorder, 1f))
                {
                    e.Graphics.DrawLine(pen, 0, _pnlToolbar.Height - 1, _pnlToolbar.Width, _pnlToolbar.Height - 1);
                }
            };
            this.Controls.Add(_pnlToolbar);

            _lblTitle = new Label
            {
                Text = $"🧾  فاتورة الحجز رقم: {_bookingRef}",
                Dock = DockStyle.Right,
                Width = 360,
                Font = UITheme.GetFont(12.5f, FontStyle.Bold),
                ForeColor = UITheme.TextDark,
                TextAlign = ContentAlignment.MiddleRight,
                RightToLeft = RightToLeft.No
            };
            _pnlToolbar.Controls.Add(_lblTitle);

            // Left-aligned action buttons inside FlowLayoutPanel
            FlowLayoutPanel flpActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 640,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 1, 0, 0)
            };
            _pnlToolbar.Controls.Add(flpActions);

            Button btnClose = CreateToolbarButton("✕  إغلاق", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28), 96);
            btnClose.Click += (s, e) => this.Close();

            Button btnPrint = CreateToolbarButton("🖨️  طباعة الفاتورة", UITheme.PrimaryTeal, Color.White, 152);
            btnPrint.Click += (s, e) => PrintInvoice(showPreviewDialog: false);

            Button btnPreview = CreateToolbarButton("📄  معاينة / PDF", UITheme.TableHeaderBlue, Color.White, 140);
            btnPreview.Click += (s, e) => PrintInvoice(showPreviewDialog: true);

            Button btnRefresh = CreateToolbarButton("🔄  تحديث", UITheme.SoftTintBg, UITheme.TextDark, 96);
            btnRefresh.Click += (s, e) => ReloadInvoice();

            Button btnZoomOut = CreateToolbarButton("🔍-", UITheme.SoftTintBg, UITheme.TextDark, 46);
            btnZoomOut.Click += (s, e) => SetZoom(_zoom - 0.10f);

            _lblZoom = new Label
            {
                Text = "92%",
                Size = new Size(52, 38),
                Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                ForeColor = UITheme.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(2, 0, 2, 0)
            };

            Button btnZoomIn = CreateToolbarButton("🔍+", UITheme.SoftTintBg, UITheme.TextDark, 46);
            btnZoomIn.Click += (s, e) => SetZoom(_zoom + 0.10f);

            flpActions.Controls.Add(btnClose);
            flpActions.Controls.Add(btnPrint);
            flpActions.Controls.Add(btnPreview);
            flpActions.Controls.Add(btnRefresh);
            flpActions.Controls.Add(btnZoomIn);
            flpActions.Controls.Add(_lblZoom);
            flpActions.Controls.Add(btnZoomOut);

            // Scrollable Paper Backdrop
            _pnlCanvasScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = UITheme.PageBg,
                Padding = new Padding(24)
            };
            UITheme.EnableDoubleBuffer(_pnlCanvasScroll);
            this.Controls.Add(_pnlCanvasScroll);
            _pnlCanvasScroll.BringToFront();

            _paperCanvas = new InvoicePaperCanvas(this);
            _pnlCanvasScroll.Controls.Add(_paperCanvas);
            _pnlCanvasScroll.Resize += (s, e) => LayoutPaperCanvas();
            UpdateZoomLabel();
            LayoutPaperCanvas();
        }

        private Button CreateToolbarButton(string text, Color backColor, Color foreColor, int width)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = UITheme.GetFont(9.5f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4, 0, 4, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UITheme.BlendColors(backColor, Color.Black, 0.08f);
            UITheme.ApplyRoundedCorners(btn, 9);
            return btn;
        }

        private void SetZoom(float nextZoom)
        {
            _zoom = Math.Max(0.55f, Math.Min(1.50f, nextZoom));
            UpdateZoomLabel();
            LayoutPaperCanvas();
            _paperCanvas.Invalidate();
        }

        private void UpdateZoomLabel()
        {
            if (_lblZoom != null)
            {
                _lblZoom.Text = $"{Math.Round(_zoom * 100)}%";
            }
        }

        private void LayoutPaperCanvas()
        {
            if (_paperCanvas == null || _pnlCanvasScroll == null) return;
            int w = (int)Math.Round(PageWidth * _zoom) + 20;
            int h = (int)Math.Round(PageHeight * _zoom) + 20;
            _paperCanvas.Size = new Size(w, h);
            int availW = _pnlCanvasScroll.ClientSize.Width;
            int x = Math.Max(20, (availW - w) / 2);
            _paperCanvas.Location = new Point(x, 20);
        }

        private void ReloadInvoice()
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                _invoice = LoadInvoiceData(_bookingRef);
                _paperCanvas.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل بيانات الفاتورة:\n" + ex.Message,
                    "خطأ في الفاتورة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
                );
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void PrintInvoice(bool showPreviewDialog)
        {
            if (_invoice == null) return;
            try
            {
                using (var doc = new PrintDocument())
                {
                    doc.DocumentName = $"فاتورة_{_invoice.BookingRef}";
                    doc.DefaultPageSettings.Margins = new Margins(0, 0, 0, 0);
                    doc.PrintPage += (s, e) =>
                    {
                        Rectangle pageBounds = e.PageBounds;
                        if (pageBounds.Width <= 0 || pageBounds.Height <= 0)
                        {
                            pageBounds = new Rectangle(0, 0, PageWidth, PageHeight);
                        }

                        var state = e.Graphics.Save();
                        float sx = (float)pageBounds.Width / PageWidth;
                        float sy = (float)pageBounds.Height / PageHeight;
                        float scale = Math.Min(sx, sy);
                        float dx = (pageBounds.Width - PageWidth * scale) / 2f;
                        float dy = (pageBounds.Height - PageHeight * scale) / 2f;
                        e.Graphics.TranslateTransform(dx, dy);
                        e.Graphics.ScaleTransform(scale, scale);

                        DrawInvoiceContent(e.Graphics, new Rectangle(0, 0, PageWidth, PageHeight));
                        e.Graphics.Restore(state);
                        e.HasMorePages = false;
                    };

                    if (showPreviewDialog)
                    {
                        using (var preview = new PrintPreviewDialog())
                        {
                            preview.Document = doc;
                            preview.WindowState = FormWindowState.Maximized;
                            preview.RightToLeft = RightToLeft.Yes;
                            preview.ShowDialog(this);
                        }
                    }
                    else
                    {
                        using (var dlg = new PrintDialog())
                        {
                            dlg.Document = doc;
                            dlg.UseEXDialog = true;
                            if (dlg.ShowDialog(this) == DialogResult.OK)
                            {
                                doc.Print();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "تعذر إتمام الطباعة:\n" + ex.Message,
                    "تنبيه الطباعة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading
                );
            }
        }

        // ==================================================================
        //  DATA LOADING FROM DATABASEHELPER
        // ==================================================================
        private InvoiceViewModel LoadInvoiceData(string bookingRef)
        {
            var vm = new InvoiceViewModel
            {
                BookingRef = bookingRef,
                HotelName = "فندق السرايا",
                HotelAddress = "شارع النخيل الرئيسي، طرابلس، ليبيا",
                HotelPhone = "+218 91 123 4567",
                HotelEmail = "info@sarayahotel.ly",
                EmployeeName = "موظف الاستقبال",
                Status = "حجز مؤكد",
                MealPlan = "[إقامة فقط - Room Only]",
                IssuedAt = DateTime.Now,
                CheckIn = DateTime.Today,
                CheckOut = DateTime.Today.AddDays(1)
            };

            // 1. HotelSettings
            try
            {
                DataTable dtHotel = DatabaseHelper.ExecuteQuery("SELECT TOP 1 HotelName, Address, Phone, Email FROM HotelSettings");
                if (dtHotel != null && dtHotel.Rows.Count > 0)
                {
                    var r = dtHotel.Rows[0];
                    if (r["HotelName"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["HotelName"].ToString()))
                        vm.HotelName = r["HotelName"].ToString();
                    if (r["Address"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Address"].ToString()))
                        vm.HotelAddress = r["Address"].ToString();
                    if (r["Phone"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Phone"].ToString()))
                        vm.HotelPhone = r["Phone"].ToString();
                    if (r["Email"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["Email"].ToString()))
                        vm.HotelEmail = r["Email"].ToString();
                }
            }
            catch { }

            // 2. Booking Header
            string selectedServicesRaw = string.Empty;
            DataTable dtBooking = DatabaseHelper.ExecuteQuery(
                "SELECT b.BookingRef, b.GuestPassport, b.BookingTimestamp, b.CheckIn, b.CheckOut, " +
                "b.TotalAmount, b.Status, b.MealPlan, b.SelectedServices, " +
                "ISNULL(u.FullName, N'موظف الاستقبال') AS EmployeeName " +
                "FROM Bookings b " +
                "LEFT JOIN Users u ON b.CreatedByPassportNumber = u.PassportNumber " +
                "WHERE b.BookingRef = @ref",
                new Dictionary<string, object> { { "@ref", bookingRef } });

            if (dtBooking != null && dtBooking.Rows.Count > 0)
            {
                var r = dtBooking.Rows[0];
                vm.IssuedAt = Convert.ToDateTime(r["BookingTimestamp"]);
                vm.CheckIn = Convert.ToDateTime(r["CheckIn"]);
                vm.CheckOut = Convert.ToDateTime(r["CheckOut"]);
                vm.TotalAmount = Convert.ToDecimal(r["TotalAmount"]);
                vm.Status = r["Status"]?.ToString() ?? "حجز مؤكد";
                vm.MealPlan = r["MealPlan"]?.ToString() ?? "[إقامة فقط - Room Only]";
                selectedServicesRaw = r["SelectedServices"]?.ToString() ?? string.Empty;
                vm.EmployeeName = r["EmployeeName"]?.ToString() ?? "موظف الاستقبال";
                vm.GuestPassport = r["GuestPassport"]?.ToString() ?? "-";
            }

            vm.Nights = Math.Max(1, (vm.CheckOut.Date - vm.CheckIn.Date).Days);

            // 3. Rooms & Guests
            DataTable dtGuests = DatabaseHelper.ExecuteQuery(
                "SELECT bg.RoomNumber, bg.GuestPassportNumber, bg.FullName, bg.PhoneNumber, bg.Gender, " +
                "ISNULL(r.RoomType, N'غرفة فندقية') AS RoomType, ISNULL(r.PricePerNight, 0) AS PricePerNight " +
                "FROM BookingGuests bg " +
                "LEFT JOIN Rooms r ON r.RoomNumber = bg.RoomNumber " +
                "WHERE bg.BookingRef = @ref " +
                "ORDER BY bg.RoomNumber ASC",
                new Dictionary<string, object> { { "@ref", bookingRef } });

            var roomGroups = new Dictionary<int, InvoiceRoomGroup>();
            int totalGuests = 0;

            if (dtGuests != null)
            {
                foreach (DataRow gr in dtGuests.Rows)
                {
                    totalGuests++;
                    int roomNo = Convert.ToInt32(gr["RoomNumber"]);
                    string gName = gr["FullName"]?.ToString() ?? "نزيل";
                    string gPass = gr["GuestPassportNumber"]?.ToString() ?? "";
                    string gPhone = gr["PhoneNumber"]?.ToString() ?? "";

                    if (string.IsNullOrEmpty(vm.GuestName))
                    {
                        vm.GuestName = gName;
                        if (!string.IsNullOrEmpty(gPass)) vm.GuestPassport = gPass;
                        if (!string.IsNullOrEmpty(gPhone)) vm.GuestPhone = gPhone;
                    }

                    if (!roomGroups.TryGetValue(roomNo, out var grp))
                    {
                        grp = new InvoiceRoomGroup
                        {
                            RoomNumber = roomNo,
                            RoomType = RoomsControl.GetRoomTypeArabic(gr["RoomType"]?.ToString() ?? ""),
                            PricePerNight = Convert.ToDecimal(gr["PricePerNight"])
                        };
                        roomGroups[roomNo] = grp;
                    }
                    grp.GuestNames.Add(gName);
                }
            }

            if (string.IsNullOrEmpty(vm.GuestName)) vm.GuestName = "نزيل الفندق";
            if (string.IsNullOrEmpty(vm.GuestPhone)) vm.GuestPhone = "-";
            vm.TotalGuests = Math.Max(1, totalGuests);
            vm.RoomsCount = roomGroups.Count;

            // 4. Build Line Items
            decimal roomsTotal = 0m;
            foreach (var grp in roomGroups.Values.OrderBy(x => x.RoomNumber))
            {
                decimal lineTotal = grp.PricePerNight * vm.Nights;
                roomsTotal += lineTotal;
                string cleanRoomType = grp.RoomType ?? "";
                int parenIdx = cleanRoomType.IndexOf('(');
                if (parenIdx > 0) cleanRoomType = cleanRoomType.Substring(0, parenIdx).Trim();

                vm.Items.Add(new InvoiceLineItem
                {
                    Title = $"إقامة غرفة رقم {grp.RoomNumber} — {cleanRoomType}",
                    Subtitle = grp.GuestNames.Count > 0 ? "النزلاء: " + string.Join("، ", grp.GuestNames) : "",
                    UnitPrice = grp.PricePerNight,
                    QuantityLabel = $"{vm.Nights} ليلة",
                    LineTotal = lineTotal
                });
            }
            vm.RoomsSubtotal = roomsTotal;

            // Meal plan price lookup
            decimal mealUnitPrice = 0m;
            try
            {
                DataTable dtMeal = DatabaseHelper.ExecuteQuery(
                    "SELECT BasePrice FROM Packages WHERE PackageName = @mp",
                    new Dictionary<string, object> { { "@mp", vm.MealPlan } });
                if (dtMeal != null && dtMeal.Rows.Count > 0 && dtMeal.Rows[0]["BasePrice"] != DBNull.Value)
                {
                    mealUnitPrice = Convert.ToDecimal(dtMeal.Rows[0]["BasePrice"]);
                }
            }
            catch { }

            decimal mealTotal = mealUnitPrice * vm.TotalGuests * vm.Nights;
            vm.MealsSubtotal = mealTotal;
            vm.Items.Add(new InvoiceLineItem
            {
                Title = $"باقة الوجبات: {vm.MealPlan}",
                Subtitle = mealUnitPrice > 0 ? $"{vm.TotalGuests} نزيل × {vm.Nights} ليلة" : "إقامة سكنية بدون وجبات إضافية",
                UnitPrice = mealUnitPrice,
                QuantityLabel = mealUnitPrice > 0 ? $"{vm.TotalGuests * vm.Nights}" : "مشمولة",
                LineTotal = mealTotal
            });

            // Additional services lookup & parsing
            var serviceCatalog = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            try
            {
                DataTable dtSvcs = DatabaseHelper.ExecuteQuery("SELECT ServiceName, Price FROM Services");
                if (dtSvcs != null)
                {
                    foreach (DataRow sr in dtSvcs.Rows)
                    {
                        serviceCatalog[sr["ServiceName"].ToString().Trim()] = Convert.ToDecimal(sr["Price"]);
                    }
                }
            }
            catch { }

            decimal servicesTotal = 0m;
            if (!string.IsNullOrWhiteSpace(selectedServicesRaw))
            {
                var parts = selectedServicesRaw.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var raw in parts)
                {
                    string item = raw.Trim();
                    if (string.IsNullOrEmpty(item)) continue;
                    if (item.StartsWith("باقة وجبات الطعام", StringComparison.OrdinalIgnoreCase)) continue;

                    string cleanTitle = item;
                    if (cleanTitle.StartsWith("خدمة إضافية:"))
                        cleanTitle = cleanTitle.Substring("خدمة إضافية:".Length).Trim();
                    else if (cleanTitle.StartsWith("خدمة إضافية"))
                        cleanTitle = cleanTitle.Substring("خدمة إضافية".Length).Trim();

                    decimal svcPrice = 0m;
                    var priceMatch = Regex.Match(cleanTitle, @"\(\s*([0-9]+(?:[.,][0-9]+)?)\s*د\.ل\s*\)");
                    if (priceMatch.Success)
                    {
                        string numTxt = priceMatch.Groups[1].Value.Replace(",", "");
                        decimal.TryParse(numTxt, NumberStyles.Any, CultureInfo.InvariantCulture, out svcPrice);
                        cleanTitle = Regex.Replace(cleanTitle, @"\(\s*[0-9]+(?:[.,][0-9]+)?\s*د\.ل\s*\)", "").Trim();
                    }
                    else if (serviceCatalog.TryGetValue(cleanTitle, out decimal catalogPrice))
                    {
                        svcPrice = catalogPrice;
                    }

                    servicesTotal += svcPrice;
                    vm.Items.Add(new InvoiceLineItem
                    {
                        Title = $"خدمة إضافية: {cleanTitle}",
                        Subtitle = "خدمة فندقية مضافة للحجز",
                        UnitPrice = svcPrice,
                        QuantityLabel = "1",
                        LineTotal = svcPrice
                    });
                }
            }
            vm.ServicesSubtotal = servicesTotal;

            decimal computedSum = roomsTotal + mealTotal + servicesTotal;
            if (vm.TotalAmount <= 0 && computedSum > 0)
            {
                vm.TotalAmount = computedSum;
            }
            else if (Math.Abs(vm.TotalAmount - computedSum) > 0.01m)
            {
                decimal diff = vm.TotalAmount - computedSum;
                vm.Items.Add(new InvoiceLineItem
                {
                    Title = diff >= 0 ? "رسوم وتعديلات إضافية" : "خصم / تسوية مالية",
                    Subtitle = "مطابقة الإجمالي النهائي المعتمد",
                    UnitPrice = Math.Abs(diff),
                    QuantityLabel = "1",
                    LineTotal = diff
                });
            }

            return vm;
        }

        // ==================================================================
        //  GDI+ VECTOR A4 INVOICE RENDERER (Shared by Screen & Print)
        // ==================================================================
        private void DrawInvoiceContent(Graphics g, Rectangle page)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Paper fill
            using (var bgBrush = new SolidBrush(Color.White))
            {
                g.FillRectangle(bgBrush, page);
            }

            if (_invoice == null) return;

            int margin = 38;
            int contentW = page.Width - margin * 2;
            int y = 0;

            using (var sfRight = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.DirectionRightToLeft })
            using (var sfLeft = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.DirectionRightToLeft })
            using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.DirectionRightToLeft })
            using (var fHotel = UITheme.GetFont(19f, FontStyle.Bold))
            using (var fSub = UITheme.GetFont(9.5f, FontStyle.Regular))
            using (var fBadge = UITheme.GetFont(11f, FontStyle.Bold))
            using (var fCardTitle = UITheme.GetFont(10.5f, FontStyle.Bold))
            using (var fLabel = UITheme.GetFont(9.5f, FontStyle.Regular))
            using (var fVal = UITheme.GetFont(9.5f, FontStyle.Bold))
            using (var fTblHeader = UITheme.GetFont(9.5f, FontStyle.Bold))
            using (var fTblCell = UITheme.GetFont(9.5f, FontStyle.Regular))
            using (var fTblSub = UITheme.GetFont(8.2f, FontStyle.Regular))
            using (var fTotal = UITheme.GetFont(13f, FontStyle.Bold))
            {
                // 1. Top Teal Header Banner
                int headerH = 138;
                using (var headerBrush = new SolidBrush(UITheme.PrimaryTeal))
                {
                    g.FillRectangle(headerBrush, 0, 0, page.Width, headerH);
                }
                // Turquoise bottom accent strip on header
                using (var stripBrush = new SolidBrush(UITheme.Turquoise))
                {
                    g.FillRectangle(stripBrush, 0, headerH - 5, page.Width, 5);
                }

                // Circular Logo on Right side
                int logoSize = 78;
                Rectangle logoRect = new Rectangle(page.Width - margin - logoSize, 28, logoSize, logoSize);
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(whiteBrush, logoRect);
                }
                if (_logoImage != null)
                {
                    var clipState = g.Save();
                    using (var gp = new GraphicsPath())
                    {
                        gp.AddEllipse(logoRect);
                        g.SetClip(gp);
                        int pad = 10;
                        g.DrawImage(_logoImage, new Rectangle(logoRect.X + pad, logoRect.Y + pad, logoSize - pad * 2, logoSize - pad * 2));
                    }
                    g.Restore(clipState);
                }
                else
                {
                    using (var tealBrush = new SolidBrush(UITheme.PrimaryTeal))
                    using (var fMono = UITheme.GetFont(22f, FontStyle.Bold))
                    {
                        g.DrawString("H", fMono, tealBrush, logoRect, sfCenter);
                    }
                }

                // Hotel Title & Contact on Right next to logo
                int textRightX = logoRect.Left - 16;
                string ltrPhone = "\u200E" + _invoice.HotelPhone;
                using (var whiteBrush = new SolidBrush(Color.White))
                using (var lightCyanBrush = new SolidBrush(Color.FromArgb(224, 247, 250)))
                {
                    g.DrawString(_invoice.HotelName, fHotel, whiteBrush, new RectangleF(margin + 250, 24, textRightX - (margin + 250), 38), sfRight);
                    g.DrawString(_invoice.HotelAddress, fSub, lightCyanBrush, new RectangleF(margin + 250, 64, textRightX - (margin + 250), 22), sfRight);
                    g.DrawString($"{ltrPhone}  •  {_invoice.HotelEmail}", fSub, lightCyanBrush, new RectangleF(margin + 250, 88, textRightX - (margin + 250), 22), sfRight);
                }

                // Invoice Title & Reference on Left
                Rectangle leftHeaderRect = new Rectangle(margin, 24, 235, 88);
                using (var pillPath = UITheme.GetRoundedRectPath(new Rectangle(margin, 26, 220, 34), 10))
                using (var pillBrush = new SolidBrush(Color.FromArgb(40, Color.White)))
                {
                    g.FillPath(pillBrush, pillPath);
                }
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.DrawString("فاتورة ضريبية معتمدة", fBadge, whiteBrush, new RectangleF(margin, 27, 220, 32), sfCenter);
                    g.DrawString($"رقم المرجع: {_invoice.BookingRef}", fCardTitle, whiteBrush, new RectangleF(margin, 66, 220, 24), sfCenter);
                }

                // Paid status pill
                using (var statusPath = UITheme.GetRoundedRectPath(new Rectangle(margin + 32, 94, 156, 24), 8))
                using (var mintBrush = new SolidBrush(UITheme.PastelMint))
                using (var greenText = new SolidBrush(UITheme.Success))
                {
                    g.FillPath(mintBrush, statusPath);
                    g.DrawString("مدفوعة بالكامل  ✓", UITheme.GetFont(8.8f, FontStyle.Bold), greenText, new RectangleF(margin + 32, 94, 156, 24), sfCenter);
                }

                y = headerH + 24;

                // 2. Two Info Cards Side-by-Side
                int cardGap = 16;
                int cardW = (contentW - cardGap) / 2;
                int cardH = 148;
                Rectangle rightCard = new Rectangle(margin + cardW + cardGap, y, cardW, cardH);
                Rectangle leftCard = new Rectangle(margin, y, cardW, cardH);

                DrawInfoCard(g, rightCard, "بيانات النزيل والحجز", UITheme.PrimaryTeal, new[]
                {
                    ("النزيل الرئيسي:", _invoice.GuestName),
                    ("رقم الجواز / الهوية:", _invoice.GuestPassport),
                    ("رقم الهاتف:", _invoice.GuestPhone),
                    ("الغرف / النزلاء:", $"{_invoice.RoomsCount} غرفة  •  {_invoice.TotalGuests} نزيل")
                }, fCardTitle, fLabel, fVal, sfRight, sfLeft);

                DrawInfoCard(g, leftCard, "تفاصيل الإقامة والإصدار", UITheme.TableHeaderBlue, new[]
                {
                    ("تاريخ الإصدار:", _invoice.IssuedAt.ToString("yyyy-MM-dd  HH:mm")),
                    ("تاريخ الوصول:", _invoice.CheckIn.ToString("yyyy-MM-dd")),
                    ("تاريخ المغادرة:", _invoice.CheckOut.ToString("yyyy-MM-dd") + $" ({_invoice.Nights} ليلة)"),
                    ("موظف الاستقبال:", _invoice.EmployeeName)
                }, fCardTitle, fLabel, fVal, sfRight, sfLeft);

                y += cardH + 22;

                // 3. Section Heading for Line Items
                using (var darkBrush = new SolidBrush(UITheme.TextDark))
                {
                    g.DrawString("تفاصيل البنود والخدمات الفندقية", UITheme.GetFont(11f, FontStyle.Bold), darkBrush, new RectangleF(margin, y, contentW, 28), sfRight);
                }
                y += 32;

                // Table Column Widths (RTL: # on rightmost, Total on leftmost)
                int colTotalW = 125;
                int colQtyW = 105;
                int colUnitW = 115;
                int colIdxW = 44;
                int colDescW = contentW - (colTotalW + colQtyW + colUnitW + colIdxW);

                int xTotal = margin;
                int xQty = xTotal + colTotalW;
                int xUnit = xQty + colQtyW;
                int xDesc = xUnit + colUnitW;
                int xIdx = xDesc + colDescW;

                // Table Header
                int tblHeaderH = 38;
                using (var hdrPath = UITheme.GetRoundedRectPath(new Rectangle(margin, y, contentW, tblHeaderH), 8))
                using (var hdrBrush = new SolidBrush(UITheme.PrimaryTeal))
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.FillPath(hdrBrush, hdrPath);
                    g.DrawString("#", fTblHeader, whiteBrush, new RectangleF(xIdx, y, colIdxW, tblHeaderH), sfCenter);
                    g.DrawString("البيان والوصف", fTblHeader, whiteBrush, new RectangleF(xDesc + 8, y, colDescW - 16, tblHeaderH), sfRight);
                    g.DrawString("سعر الوحدة", fTblHeader, whiteBrush, new RectangleF(xUnit, y, colUnitW, tblHeaderH), sfCenter);
                    g.DrawString("الكمية / المدة", fTblHeader, whiteBrush, new RectangleF(xQty, y, colQtyW, tblHeaderH), sfCenter);
                    g.DrawString("الإجمالي (د.ل)", fTblHeader, whiteBrush, new RectangleF(xTotal, y, colTotalW, tblHeaderH), sfCenter);
                }
                y += tblHeaderH + 4;

                // Table Rows
                int maxTableBottom = page.Height - 285;
                using (var darkBrush = new SolidBrush(UITheme.TextDark))
                using (var mutedBrush = new SolidBrush(UITheme.TextMuted))
                using (var rowPen = new Pen(UITheme.CardBorder, 1f))
                {
                    for (int i = 0; i < _invoice.Items.Count; i++)
                    {
                        var item = _invoice.Items[i];
                        bool hasSub = !string.IsNullOrWhiteSpace(item.Subtitle);
                        int rowH = hasSub ? 50 : 38;
                        if (y + rowH > maxTableBottom) break;

                        if (i % 2 == 1)
                        {
                            using (var altBrush = new SolidBrush(UITheme.SoftTintBg))
                            {
                                g.FillRectangle(altBrush, margin, y, contentW, rowH);
                            }
                        }

                        g.DrawString((i + 1).ToString(), fTblCell, mutedBrush, new RectangleF(xIdx, y, colIdxW, rowH), sfCenter);
                        if (hasSub)
                        {
                            g.DrawString(item.Title, fVal, darkBrush, new RectangleF(xDesc + 8, y + 5, colDescW - 16, 22), sfRight);
                            g.DrawString(item.Subtitle, fTblSub, mutedBrush, new RectangleF(xDesc + 8, y + 26, colDescW - 16, 18), sfRight);
                        }
                        else
                        {
                            g.DrawString(item.Title, fVal, darkBrush, new RectangleF(xDesc + 8, y, colDescW - 16, rowH), sfRight);
                        }

                        g.DrawString($"{item.UnitPrice:N2}", fTblCell, darkBrush, new RectangleF(xUnit, y, colUnitW, rowH), sfCenter);
                        g.DrawString(item.QuantityLabel, fTblCell, mutedBrush, new RectangleF(xQty, y, colQtyW, rowH), sfCenter);
                        g.DrawString($"{item.LineTotal:N2}", fVal, darkBrush, new RectangleF(xTotal, y, colTotalW, rowH), sfCenter);

                        g.DrawLine(rowPen, margin, y + rowH, margin + contentW, y + rowH);
                        y += rowH;
                    }
                }

                // 4. Bottom Financial Summary (Left) & Stamp/Thank You (Right)
                int summaryY = Math.Max(y + 22, page.Height - 255);
                int summaryW = 335;
                int notesW = contentW - summaryW - 18;
                Rectangle summaryRect = new Rectangle(margin, summaryY, summaryW, 165);
                Rectangle notesRect = new Rectangle(margin + summaryW + 18, summaryY, notesW, 165);

                // Financial Summary Box
                using (var sPath = UITheme.GetRoundedRectPath(summaryRect, 12))
                using (var sBrush = new SolidBrush(UITheme.SoftTintBg))
                using (var sPen = new Pen(UITheme.CardBorder, 1f))
                {
                    g.FillPath(sBrush, sPath);
                    g.DrawPath(sPen, sPath);
                }

                int sy = summaryY + 14;
                DrawSummaryLine(g, summaryRect, sy, "إجمالي الإقامة (الغرف):", $"{_invoice.RoomsSubtotal:N2} د.ل", fLabel, fVal, sfRight, sfLeft);
                sy += 26;
                DrawSummaryLine(g, summaryRect, sy, "إجمالي باقة الوجبات:", $"{_invoice.MealsSubtotal:N2} د.ل", fLabel, fVal, sfRight, sfLeft);
                sy += 26;
                DrawSummaryLine(g, summaryRect, sy, "إجمالي الخدمات الإضافية:", $"{_invoice.ServicesSubtotal:N2} د.ل", fLabel, fVal, sfRight, sfLeft);

                Rectangle grandRect = new Rectangle(summaryRect.X + 10, summaryRect.Bottom - 54, summaryRect.Width - 20, 44);
                using (var gPath = UITheme.GetRoundedRectPath(grandRect, 10))
                using (var gBrush = new SolidBrush(UITheme.PrimaryTeal))
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    g.FillPath(gBrush, gPath);
                    g.DrawString("الإجمالي النهائي:", fBadge, whiteBrush, new RectangleF(grandRect.X + 12, grandRect.Y, grandRect.Width - 24, grandRect.Height), sfRight);
                    g.DrawString($"{_invoice.TotalAmount:N2} د.ل", fTotal, whiteBrush, new RectangleF(grandRect.X + 12, grandRect.Y, grandRect.Width - 24, grandRect.Height), sfLeft);
                }

                // Notes & Stamp Box
                using (var nPath = UITheme.GetRoundedRectPath(notesRect, 12))
                using (var nBrush = new SolidBrush(Color.White))
                using (var nPen = new Pen(UITheme.CardBorder, 1f))
                {
                    g.FillPath(nBrush, nPath);
                    g.DrawPath(nPen, nPath);
                }
                using (var tealBrush = new SolidBrush(UITheme.PrimaryTeal))
                using (var darkBrush = new SolidBrush(UITheme.TextDark))
                using (var mutedBrush = new SolidBrush(UITheme.TextMuted))
                {
                    g.DrawString("ملاحظات واعتماد الفاتورة", fCardTitle, tealBrush, new RectangleF(notesRect.X + 14, notesRect.Y + 12, notesRect.Width - 28, 24), sfRight);
                    g.DrawString(
                        "شكراً لاختياركم " + _invoice.HotelName + ". يسعدنا دائماً خدمتكم وتوفير إقامة مريحة وآمنة.",
                        fLabel, darkBrush,
                        new RectangleF(notesRect.X + 14, notesRect.Y + 40, notesRect.Width - 28, 44), sfRight);

                    using (var dashPen = new Pen(UITheme.CardBorder, 1f) { DashStyle = DashStyle.Dash })
                    {
                        g.DrawLine(dashPen, notesRect.X + 18, notesRect.Bottom - 44, notesRect.Right - 18, notesRect.Bottom - 44);
                    }
                    g.DrawString("توقيع موظف الاستقبال: " + _invoice.EmployeeName, fTblSub, mutedBrush, new RectangleF(notesRect.X + 14, notesRect.Bottom - 36, notesRect.Width - 28, 22), sfRight);
                    g.DrawString("ختم الفندق المعتمد", fTblSub, mutedBrush, new RectangleF(notesRect.X + 14, notesRect.Bottom - 36, notesRect.Width - 28, 22), sfLeft);
                }

                // 5. Bottom Footer Strip
                int footerY = page.Height - 54;
                using (var fPen = new Pen(UITheme.CardBorder, 1f))
                {
                    g.DrawLine(fPen, margin, footerY, page.Width - margin, footerY);
                }
                using (var mutedBrush = new SolidBrush(UITheme.TextMuted))
                {
                    g.DrawString(
                        $"{_invoice.HotelName}  •  {_invoice.HotelAddress}  •  \u200E{_invoice.HotelPhone}",
                        fTblSub, mutedBrush,
                        new RectangleF(margin, footerY + 10, contentW, 24), sfRight);
                    g.DrawString(
                        $"تاريخ الطباعة: {DateTime.Now:yyyy-MM-dd HH:mm}",
                        fTblSub, mutedBrush,
                        new RectangleF(margin, footerY + 10, contentW, 24), sfLeft);
                }
            }
        }

        private void DrawInfoCard(
            Graphics g, Rectangle rect, string title, Color accent,
            (string Key, string Value)[] rows,
            Font fTitle, Font fKey, Font fVal,
            StringFormat sfRight, StringFormat sfLeft)
        {
            using (var path = UITheme.GetRoundedRectPath(rect, 12))
            using (var fill = new SolidBrush(UITheme.SoftTintBg))
            using (var pen = new Pen(UITheme.CardBorder, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);

                var state = g.Save();
                g.SetClip(path);
                using (var barBrush = new SolidBrush(accent))
                {
                    g.FillRectangle(barBrush, rect.Right - 5, rect.Y, 5, rect.Height);
                }
                g.Restore(state);
            }

            using (var accentBrush = new SolidBrush(accent))
            using (var keyBrush = new SolidBrush(UITheme.TextMuted))
            using (var valBrush = new SolidBrush(UITheme.TextDark))
            {
                g.DrawString(title, fTitle, accentBrush, new RectangleF(rect.X + 12, rect.Y + 10, rect.Width - 26, 24), sfRight);
                int ry = rect.Y + 40;
                foreach (var row in rows)
                {
                    g.DrawString(row.Key, fKey, keyBrush, new RectangleF(rect.X + 14, ry, rect.Width - 28, 22), sfRight);
                    g.DrawString(row.Value, fVal, valBrush, new RectangleF(rect.X + 14, ry, rect.Width - 135, 22), sfLeft);
                    ry += 24;
                }
            }
        }

        private void DrawSummaryLine(
            Graphics g, Rectangle rect, int y, string label, string value,
            Font fLabel, Font fVal, StringFormat sfRight, StringFormat sfLeft)
        {
            using (var mutedBrush = new SolidBrush(UITheme.TextMuted))
            using (var darkBrush = new SolidBrush(UITheme.TextDark))
            {
                g.DrawString(label, fLabel, mutedBrush, new RectangleF(rect.X + 14, y, rect.Width - 28, 22), sfRight);
                g.DrawString(value, fVal, darkBrush, new RectangleF(rect.X + 14, y, rect.Width - 28, 22), sfLeft);
            }
        }

        // ==================================================================
        //  INNER CLASSES
        // ==================================================================
        private class InvoicePaperCanvas : Control
        {
            private readonly FrmInvoiceViewer _owner;

            public InvoicePaperCanvas(FrmInvoiceViewer owner)
            {
                _owner = owner;
                SetStyle(
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.UserPaint |
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.ResizeRedraw,
                    true);
                BackColor = UITheme.PageBg;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                int paperW = (int)Math.Round(PageWidth * _owner._zoom);
                int paperH = (int)Math.Round(PageHeight * _owner._zoom);
                Rectangle shadowRect = new Rectangle(12, 12, paperW, paperH);

                using (var shadowBrush = new SolidBrush(Color.FromArgb(26, 15, 23, 42)))
                {
                    g.FillRectangle(shadowBrush, shadowRect);
                }

                var state = g.Save();
                g.TranslateTransform(8, 8);
                g.ScaleTransform(_owner._zoom, _owner._zoom);
                _owner.DrawInvoiceContent(g, new Rectangle(0, 0, PageWidth, PageHeight));
                g.Restore(state);

                using (var borderPen = new Pen(UITheme.CardBorder, 1f))
                {
                    g.DrawRectangle(borderPen, 8, 8, paperW, paperH);
                }
            }
        }

        private class InvoiceViewModel
        {
            public string BookingRef { get; set; }
            public string HotelName { get; set; }
            public string HotelAddress { get; set; }
            public string HotelPhone { get; set; }
            public string HotelEmail { get; set; }
            public string GuestName { get; set; }
            public string GuestPassport { get; set; }
            public string GuestPhone { get; set; }
            public string EmployeeName { get; set; }
            public string Status { get; set; }
            public string MealPlan { get; set; }
            public DateTime IssuedAt { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public int Nights { get; set; }
            public int RoomsCount { get; set; }
            public int TotalGuests { get; set; }
            public decimal RoomsSubtotal { get; set; }
            public decimal MealsSubtotal { get; set; }
            public decimal ServicesSubtotal { get; set; }
            public decimal TotalAmount { get; set; }
            public List<InvoiceLineItem> Items { get; } = new List<InvoiceLineItem>();
        }

        private class InvoiceRoomGroup
        {
            public int RoomNumber { get; set; }
            public string RoomType { get; set; }
            public decimal PricePerNight { get; set; }
            public List<string> GuestNames { get; } = new List<string>();
        }

        private class InvoiceLineItem
        {
            public string Title { get; set; }
            public string Subtitle { get; set; }
            public decimal UnitPrice { get; set; }
            public string QuantityLabel { get; set; }
            public decimal LineTotal { get; set; }
        }
    }
}
